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
using System.Reflection;
using Ea.Data.Driver;
using Ea.Data.Properties;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class DaoFactoryImpl : IDaoFactory
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly AbstractDriver driver;
        private readonly EntityConfigurator entityConfigurator;
        private readonly Dictionary<string, EntityPersister> persisters;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="entityConfigurator"></param>
        public DaoFactoryImpl(AbstractDriver driver, EntityConfigurator entityConfigurator)
        {
#if DEBUG
            Debug.AssertIsNotNull(driver);
            Debug.AssertIsNotNull(entityConfigurator);
#endif
            this.driver = driver;
            this.entityConfigurator = entityConfigurator;
            persisters = new Dictionary<string, EntityPersister>();
        }

        /// <summary>
        /// 获取当前数据库驱动
        /// </summary>
        public AbstractDriver Driver
        {
            get { return driver; }
        }

        /// <summary>
        /// 配置管理器
        /// </summary>
        public EntityConfigurator EntityConfigurator
        {
            get { return entityConfigurator; }
        }

        /// <summary>
        /// 注册实体
        /// </summary>
        /// <param name="entity"></param>
        internal void Register(Entity entity)
        {
#if DEBUG
            Debug.AssertIsNotNull(entity);
#endif
            persisters.Add(entity.Name, new EntityPersister(driver, this, entity));
        }

        /// <summary>
        /// 建立指定对象的持久化器
        /// </summary>
        /// <param name="entityName">对象映射名称</param>
        /// <returns></returns>
        public EntityPersister GetPersister(string entityName)
        {
            try
            {
                return persisters[entityName];
            }
            catch(KeyNotFoundException ex)
            {
                throw new EntityException($"Cannot find Entity \"{entityName}\".", ex);
            }
        }

        /// <summary>
        /// 建立指定对象的持久化器
        /// </summary>
        /// <param name="entityName">对象映射名称</param>
        /// <param name="entityPersister"></param>
        /// <returns></returns>
        public bool TryGetPersister(string entityName, out EntityPersister entityPersister)
        {
            return persisters.TryGetValue(entityName, out entityPersister);
        }

        /// <summary>
        /// 打开一个默认的数据访问器
        /// </summary>
        /// <remarks>打开的数据访问器自己管理数据连接的生命期。</remarks>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IDao OpenDao(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return new DaoImpl(runningContext, this, null, new EmptyInterceptor(), null);
        }

        /// <summary>
        /// 打开一个默认的数据访问器
        /// </summary>
        /// <remarks>打开的数据访问器自己管理数据连接的生命期。</remarks>
        /// <param name="runningContext"></param>
        /// <param name="interceptor"></param>
        /// <returns></returns>
        public IDao OpenDao(IRunningContext runningContext, IInterceptor interceptor)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return new DaoImpl(runningContext, this, null, interceptor ?? new EmptyInterceptor(), null);
        }

        /// <summary>
        /// 打开一个默认的数据访问器
        /// </summary>
        /// <remarks>打开的数据访问器自己管理数据连接的生命期。</remarks>
        /// <param name="runningContext"></param>
        /// <param name="interceptor"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public IDao OpenDao(IRunningContext runningContext, IInterceptor interceptor, DaoOptions options)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return new DaoImpl(runningContext, this, null, interceptor ?? new EmptyInterceptor(), options);
        }

        /// <summary>
        /// 使用指定的连接器打开一个数据访问器。
        /// </summary>
        /// <remarks>使用这个方法并传入已有数据库连接建立的访问器，无需管理数据库连接的生命周期。</remarks>
        /// <param name="runningContext"></param>
        /// <param name="connection"></param>
        /// <returns></returns>
        internal IDao OpenDao(IRunningContext runningContext, IDbConnection connection)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
#endif
            return new DaoImpl(runningContext, this, connection, new EmptyInterceptor(), null);
        }

        /// <summary>
        /// 使用指定的连接器打开一个数据访问器。
        /// </summary>
        /// <remarks>使用这个方法并传入已有数据库连接建立的访问器，无需管理数据库连接的生命周期。</remarks>
        /// <param name="runningContext"></param>
        /// <param name="connection"></param>
        /// <param name="interceptor"></param>
        /// <returns></returns>
        internal IDao OpenDao(IRunningContext runningContext, IDbConnection connection, IInterceptor interceptor)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(interceptor);
#endif
            return new DaoImpl(runningContext, this, connection, interceptor, null);
        }

        /// <summary>
        /// 打开一个数据库连接
        /// </summary>
        /// <returns></returns>
        public IDbConnection OpenConnection()
        {
            if (entityConfigurator.ConfigurationSection.ConnectionString.GetIsNull())
            {
                if (entityConfigurator.ConfigurationSection.IsMain)
                {
                    // 主数据库连接不上，属于致命错误，需要特殊处理
                    throw new KernelErrorException(Resources.Ex_Ea_Data_Engine_ConnectionNullException, KernelErrorType.DbConnNull);
                }
                else
                {
                    throw new ConnectionNullException(Resources.Ex_Ea_Data_Engine_ConnectionNullException);
                }
            }

            try
            {
                IDbConnection connection = driver.CreateConnection();
                connection.ConnectionString = entityConfigurator.ConfigurationSection.ConnectionString.GetValue();
                connection.Open();
                return connection;
            }
            catch (Exception ex)
            {
                if (entityConfigurator.ConfigurationSection.IsMain)
                {
                    // 主数据库连接不上，属于致命错误，需要特殊处理
                    Logger.Fatal($"连接数据库时发生异常，连接字符串：{entityConfigurator.ConfigurationSection.ConnectionString.GetValue()}。", ex);
                    throw new KernelErrorException(Resources.Ex_Ea_Data_Engine_DaoFactoryImpl_OpenFail, KernelErrorType.DbConnFail, ex);
                }
                else
                {
                    Logger.Error($"连接数据库时发生异常，连接字符串：{entityConfigurator.ConfigurationSection.ConnectionString.GetValue()}。", ex);
                    throw ConnectionException.CreateOpen(ex, entityConfigurator.ConfigurationSection.ConnectionString);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="connection"></param>
        public void CloseConnection(IDbConnection connection)
        {
            ArgumentValidation.CheckNull(nameof(connection), connection);
            try
            {
                connection.Close();
                connection.Dispose();
            }
            catch (Exception ex)
            {
                throw new ConnectionException(Resources.Ex_Ea_Data_Engine_DaoFactoryImpl_CloseFail, ex);
            }
        }
    }
}