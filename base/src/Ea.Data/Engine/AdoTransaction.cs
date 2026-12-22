// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Reflection;
using Ea.Data.Properties;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 封装数据库事务
    /// </summary>
    internal sealed class AdoTransaction : ITransaction
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly DaoImpl dao;
        private IDbTransaction dbTransaction;

        private bool begun;
        private bool committed;
        private bool rollbacked;
        private bool commitFailed;

        private readonly List<string> cacheTags = new List<string>();

        private bool disposed;

        /// <summary>
        /// 创建 <see cref="AdoTransaction"/> 对象的新实例。
        /// </summary>
        /// <param name="dao"></param>
        internal AdoTransaction(DaoImpl dao)
        {
            this.dao = dao;
        }

        /// <summary>
        /// 注册本次事务影响到的所有缓存标签
        /// </summary>
        /// <param name="tags"></param>
        public void DirtyCache(ICollection<string> tags)
        {
            cacheTags.AddRange(tags);
        }

        /// <summary>
        /// 清除本次事务内读取数据时写入的缓存。
        /// </summary>
        /// <remarks>
        /// 事务内读取会立即写缓存（不等提交），因此未提交、提交失败、隐式回滚的情况下
        /// 必须把这些缓存项清掉，避免未提交数据残留在进程缓存中。
        /// </remarks>
        private void ClearRegisteredCaches()
        {
            if (cacheTags.Count == 0)
            {
                return;
            }

            try
            {
                foreach (string cacheTag in cacheTags)
                {
                    dao.Cache.RemoveByTag(cacheTag);
                }
            }
            catch (Exception ex)
            {
                Logger.Warn("Clear registered caches fail.", ex);
            }
            finally
            {
                cacheTags.Clear();
            }
        }

        /// <summary>
        /// 使用指定的隔离级别开始进行事务处理
        /// </summary>
        /// <param name="isolationLevel"></param>
        public void Begin(IsolationLevel isolationLevel)
        {
            Logger.Debug("Begining database transaction.");

            try
            {
                dbTransaction = isolationLevel == IsolationLevel.Unspecified
                    ? dao.Connection.BeginTransaction()
                    : dao.Connection.BeginTransaction(isolationLevel);
            }
            catch (Exception ex)
            {
                Logger.Error("Begin database transaction fail.", ex);
                throw;
            }

            begun = true;
        }

        /// <summary>
        /// 数据库事务
        /// </summary>
        public IDbTransaction DbTransaction
        {
            get { return dbTransaction; }
        }

        /// <summary>
        /// 提交事务 
        /// </summary>
        public void Commit()
        {
            CheckBegun();

            dao.TasksImpl.Execute();

            Logger.Debug("Committing database transaction.");

            try
            {
                dbTransaction.Commit();
                committed = true;
                Dispose();
            }
            catch (DbException ex)
            {
                Logger.Error("Commit database transaction fail.", ex);
                commitFailed = true;
                ClearRegisteredCaches();

                // 提交阶段也可能撞上死锁，同样降级为并发冲突提示
                if (dao.Driver.IsDeadlock(ex))
                {
                    throw new ValidatingException("当前有其他操作正在修改相同的数据，请稍后重试。", ex);
                }

                throw new TransactionException(Resources.Ex_Ea_Data_Engine_AdoTransaction_CommitFailed, ex);
            }
            catch (Exception ex)
            {
                Logger.Error("Commit database transaction fail.", ex);
                commitFailed = true;
                ClearRegisteredCaches();
                throw new TransactionException(Resources.Ex_Ea_Data_Engine_AdoTransaction_CommitFailed, ex);
            }
        }

        /// <summary>
        /// 回滚事务
        /// </summary>
        public void Rollback()
        {
            CheckBegun();

            Logger.Debug("Rollbacking database transaction.");

            if (!commitFailed)
            {
                try
                {
                    dbTransaction.Rollback();
                    rollbacked = true;

                    // 清除缓存
                    ClearRegisteredCaches();

                    Dispose();
                }
                catch (Exception ex)
                {
                    Logger.Error("Rollback database transaction fail.", ex);
                    throw new TransactionException(Resources.Ex_Ea_Data_Engine_AdoTransaction_RollbackFailed, ex);
                }
            }
        }

        /// <summary>
        /// 事务是否已经回滚
        /// </summary>
        public bool Rollbacked
        {
            get { return rollbacked; }
        }

        /// <summary>
        /// 事务是否已经提交
        /// </summary>
        public bool Committed
        {
            get { return committed; }
        }

        /// <summary>
        /// 将命令对象加入到事务处理中
        /// </summary>
        /// <param name="command"></param>
        internal void Enlist(IDbCommand command)
        {
#if DEBUG
            Debug.AssertIsNotNull(command);
            Debug.AssertIsNull(command.Transaction);
#endif

            if (dbTransaction != null)
            {
                command.Transaction = dbTransaction;
            }
        }

        ///<summary>
        ///执行与释放或重置非托管资源相关的应用程序定义的任务。
        ///</summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 释放托管资源
        /// </summary>
        /// <param name="disposing">是否释放非托管资源</param>
        private void Dispose(bool disposing)
        {
            if (disposed)
            {
                return;
            }

            Logger.Debug("Dispose database transcation.");

            if (disposing)
            {
                // 未提交（using 隐式回滚、提交失败、异常退出）时清理事务内读取写下的缓存
                if (!committed)
                {
                    ClearRegisteredCaches();
                }

                if (dbTransaction != null)
                {
                    dbTransaction.Dispose();
                }
            }

            disposed = true;
        }

        /// <summary>
        /// 
        /// </summary>
        private void CheckBegun()
        {
            if (disposed)
            {
                throw new ObjectDisposedException(Resources.Ex_Ea_Data_Engine_AdoTransaction_TransactionHasDisposed);
            }

            if (!begun)
            {
                throw new TransactionException(Resources.Ex_Ea_Data_Engine_AdoTransaction_TransactionIsNotBegun);
            }
        }
    }
}