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
using System.Threading;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据读写锁：设计态（增删改元数据）持有写锁，其它线程读取元数据时持有读锁。
    /// 元数据不支持并发设计，写锁期间读请求需要等待。
    /// </summary>
    /// <remarks>
    /// <para>
    /// 与 <see cref="IMetaStorage.TryOccupy"/> 的分工：占用是数据库层按 metaPath 的写-写冲突控制，
    /// 跨进程有效；本锁是进程内的读写互斥，负责挡住同一进程内其它线程在设计态变更期间读取元数据。
    /// </para>
    /// <para>
    /// 使用 <see cref="LockRecursionPolicy.SupportsRecursion"/>，允许写锁持有线程在写锁内读元数据
    /// （例如设计态重启服务时 OnStart 需要读取元数据）。
    /// </para>
    /// </remarks>
    public sealed class MetaDataLock : IDisposable
    {
        private static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(30);

        private readonly ReaderWriterLockSlim locker = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

        /// <summary>
        /// 获取内核级单例
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static MetaDataLock Get(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<MetaDataLock>(delegate { return new MetaDataLock(); });
        }

        /// <summary>
        /// 获取读锁（返回句柄，使用 using 释放）
        /// </summary>
        /// <returns></returns>
        public IDisposable Read()
        {
            if (!locker.TryEnterReadLock(WaitTimeout))
            {
                throw new MetaException("等待元数据读锁超时，元数据可能正在被设计态修改。");
            }
            return new Releaser(locker, false);
        }

        /// <summary>
        /// 获取写锁（返回句柄，使用 using 释放）
        /// </summary>
        /// <returns></returns>
        public IDisposable Write()
        {
            if (!locker.TryEnterWriteLock(WaitTimeout))
            {
                throw new MetaException("等待元数据写锁超时，可能有其它线程正在读取元数据。");
            }
            return new Releaser(locker, true);
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            locker.Dispose();
        }

        /// <summary>
        /// 锁释放句柄
        /// </summary>
        private sealed class Releaser : IDisposable
        {
            private ReaderWriterLockSlim locker;
            private readonly bool write;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="locker"></param>
            /// <param name="write"></param>
            internal Releaser(ReaderWriterLockSlim locker, bool write)
            {
                this.locker = locker;
                this.write = write;
            }

            /// <summary>
            /// 
            /// </summary>
            public void Dispose()
            {
                ReaderWriterLockSlim current = locker;
                if (current == null)
                {
                    return;
                }
                locker = null;
                if (write)
                {
                    current.ExitWriteLock();
                }
                else
                {
                    current.ExitReadLock();
                }
            }
        }
    }
}
