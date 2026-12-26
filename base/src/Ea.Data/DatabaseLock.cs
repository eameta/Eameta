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
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Ea.Data.Driver;
using Ea.Data.Engine;

namespace Ea.Data
{
    /// <summary>
    /// 数据库级排他锁句柄
    /// </summary>
    public interface IDatabaseLockHandle : IDisposable
    {
        /// <summary>
        /// 锁资源名称
        /// </summary>
        string ResourceName { get; }

        /// <summary>
        /// 是否已获取到锁
        /// </summary>
        bool IsAcquired { get; }
    }

    /// <summary>
    /// 数据库级排他锁服务
    /// </summary>
    public interface IDatabaseLockService
    {
        /// <summary>
        /// 尝试获取指定资源的数据库级排他锁；未获取到时返回 null
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resourceName"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        IDatabaseLockHandle TryAcquire(IRunningContext runningContext, string resourceName, TimeSpan timeout);
    }

    /// <summary>
    /// 数据库锁驱动能力接口；驱动实现该接口以提供数据库级排他锁，未实现时使用进程内锁降级
    /// </summary>
    public interface IDatabaseLockDriver
    {
        /// <summary>
        /// 尝试获取数据库级排他锁；未获取到时返回 null
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dao"></param>
        /// <param name="resourceName"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        IDatabaseLockHandle TryAcquireDatabaseLock(IRunningContext runningContext, IDao dao, string resourceName, TimeSpan timeout);
    }

    /// <summary>
    /// 数据库级排他锁服务实现：由驱动实现 IDatabaseLockDriver 提供数据库锁，其它驱动降级为进程内锁
    /// </summary>
    public sealed class DatabaseLockService : IDatabaseLockService
    {
        /// <summary>
        /// 默认实例
        /// </summary>
        public static readonly DatabaseLockService Default = new DatabaseLockService();

        private static readonly object LocalLocksSync = new object();
        private static readonly Dictionary<string, object> LocalLocks = new Dictionary<string, object>(StringComparer.Ordinal);

        private DatabaseLockService()
        {
        }

        /// <summary>
        /// 尝试获取指定资源的数据库级排他锁；未获取到时返回 null
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resourceName"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        public IDatabaseLockHandle TryAcquire(IRunningContext runningContext, string resourceName, TimeSpan timeout)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(resourceName), resourceName);
            if (String.IsNullOrWhiteSpace(resourceName))
            {
                throw new ArgumentException("Lock resource name cannot be empty.", nameof(resourceName));
            }

            IDao dao = runningContext.Actuator<IDao>();
            IDatabaseLockDriver lockDriver = dao.Driver as IDatabaseLockDriver;
            if (lockDriver != null)
            {
                return lockDriver.TryAcquireDatabaseLock(runningContext, dao, resourceName, timeout);
            }
            return TryAcquireLocal(resourceName, timeout);
        }

        /// <summary>
        /// 将锁资源名称规范化为适合数据库锁标识的固定长度安全字符串
        /// </summary>
        /// <param name="resourceName"></param>
        /// <returns></returns>
        internal static string BuildLockKey(string resourceName)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(resourceName ?? String.Empty));
                StringBuilder builder = new StringBuilder(35);
                builder.Append("ea_");
                foreach (byte b in hash)
                {
                    builder.Append(b.ToString("x2", CultureInfo.InvariantCulture));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// 根据资源名称生成 PostgreSQL advisory lock 的两个 32 位键
        /// </summary>
        /// <param name="resourceName"></param>
        /// <param name="key1"></param>
        /// <param name="key2"></param>
        internal static void BuildPostgreSqlKeys(string resourceName, out int key1, out int key2)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(resourceName ?? String.Empty));
                key1 = BitConverter.ToInt32(hash, 0);
                key2 = BitConverter.ToInt32(hash, 4);
            }
        }

        /// <summary>
        /// SQL Server 使用 sp_getapplock
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dao"></param>
        /// <param name="resourceName"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        internal static IDatabaseLockHandle TryAcquireMsSql(IRunningContext runningContext, IDao dao, string resourceName, TimeSpan timeout)
        {
            string key = BuildLockKey(resourceName);
            bool transactionScoped = runningContext.IsInTransaction;
            string owner = transactionScoped ? "Transaction" : "Session";
            string sql = "DECLARE @r int; EXEC @r = sp_getapplock @Resource = N'" + key
                + "', @LockMode = 'Exclusive', @LockOwner = '" + owner
                + "', @LockTimeout = " + ToTimeoutMilliseconds(timeout)
                + "; IF @r < 0 THROW 50000, N'EA_LOCK_TIMEOUT', 1;";
            try
            {
                dao.ExecuteSql(sql);
                return new MsSqlDatabaseLockHandle(resourceName, dao, key, transactionScoped);
            }
            catch (Exception ex)
            {
                if (IsLockTimeout(ex))
                {
                    return null;
                }
                throw;
            }
        }

        /// <summary>
        /// PostgreSQL/OpenGauss 使用 advisory lock；事务内使用事务级锁，非事务使用会话级锁并显式释放
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dao"></param>
        /// <param name="resourceName"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        internal static IDatabaseLockHandle TryAcquirePostgreSql(IRunningContext runningContext, IDao dao, string resourceName, TimeSpan timeout)
        {
            int key1;
            int key2;
            BuildPostgreSqlKeys(resourceName, out key1, out key2);
            bool transactionScoped = runningContext.IsInTransaction;
            string function = transactionScoped ? "pg_try_advisory_xact_lock" : "pg_try_advisory_lock";
            string sql = "SELECT " + function + "(" + key1.ToString(CultureInfo.InvariantCulture) + ", " + key2.ToString(CultureInfo.InvariantCulture) + ")";
            int timeoutMs = ToTimeoutMilliseconds(timeout);
            DateTime deadline = timeoutMs < 0 ? DateTime.MaxValue : DateTime.UtcNow.AddMilliseconds(timeoutMs);
            while (true)
            {
                object result = ExecuteScalarSql(dao, sql);
                if (result != null && result != DBNull.Value && Convert.ToBoolean(result, CultureInfo.InvariantCulture))
                {
                    return new PostgreSqlDatabaseLockHandle(resourceName, dao, key1, key2, transactionScoped);
                }

                if (timeoutMs >= 0 && DateTime.UtcNow >= deadline)
                {
                    return null;
                }
                Thread.Sleep(50);
            }
        }

        /// <summary>
        /// MySQL 使用 GET_LOCK/RELEASE_LOCK
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="resourceName"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        internal static IDatabaseLockHandle TryAcquireMySql(IDao dao, string resourceName, TimeSpan timeout)
        {
            string key = BuildLockKey(resourceName);
            int timeoutSeconds = ToTimeoutSeconds(timeout);
            object result = ExecuteScalarSql(dao, "SELECT GET_LOCK('" + key + "', " + timeoutSeconds.ToString(CultureInfo.InvariantCulture) + ")");
            if (result == null || result == DBNull.Value || Convert.ToInt32(result, CultureInfo.InvariantCulture) != 1)
            {
                return null;
            }
            return new MySqlDatabaseLockHandle(resourceName, dao, key);
        }

        /// <summary>
        /// 执行返回标量的 SQL 语句
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="sql"></param>
        /// <returns></returns>
        private static object ExecuteScalarSql(IDao dao, string sql)
        {
            DaoImpl daoImpl = dao as DaoImpl;
            if (daoImpl == null)
            {
                throw new NotSupportedException("The current IDao implementation does not support scalar SQL execution.");
            }
            return daoImpl.ExecuteScalarSql(sql);
        }

        /// <summary>
        /// 将超时时间转换为秒（数据库 GET_LOCK 参数）
        /// </summary>
        /// <param name="timeout"></param>
        /// <returns></returns>
        private static int ToTimeoutSeconds(TimeSpan timeout)
        {
            if (timeout == Timeout.InfiniteTimeSpan || timeout < TimeSpan.Zero)
            {
                return -1;
            }
            if (timeout.TotalSeconds >= Int32.MaxValue)
            {
                return Int32.MaxValue;
            }
            return Math.Max(0, (int)Math.Ceiling(timeout.TotalSeconds));
        }

        /// <summary>
        /// 其它数据库驱动降级为当前进程内按资源名互斥
        /// </summary>
        /// <param name="resourceName"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        private IDatabaseLockHandle TryAcquireLocal(string resourceName, TimeSpan timeout)
        {
            object sync;
            lock (LocalLocksSync)
            {
                if (!LocalLocks.TryGetValue(resourceName, out sync))
                {
                    sync = new object();
                    LocalLocks.Add(resourceName, sync);
                }
            }

            int timeoutMs = ToTimeoutMilliseconds(timeout);
            bool acquired = timeoutMs < 0 ? Monitor.TryEnter(sync) : Monitor.TryEnter(sync, timeoutMs);
            return acquired ? new LocalDatabaseLockHandle(resourceName, sync) : null;
        }

        /// <summary>
        /// 将超时时间转换为毫秒（负数表示无限等待）
        /// </summary>
        /// <param name="timeout"></param>
        /// <returns></returns>
        private static int ToTimeoutMilliseconds(TimeSpan timeout)
        {
            if (timeout == Timeout.InfiniteTimeSpan || timeout < TimeSpan.Zero)
            {
                return -1;
            }
            if (timeout.TotalMilliseconds >= Int32.MaxValue)
            {
                return Int32.MaxValue;
            }
            return Math.Max(0, (int)Math.Ceiling(timeout.TotalMilliseconds));
        }

        /// <summary>
        /// 判断是否为锁获取超时异常
        /// </summary>
        /// <param name="exception"></param>
        /// <returns></returns>
        private static bool IsLockTimeout(Exception exception)
        {
            for (Exception current = exception; current != null; current = current.InnerException)
            {
                if ((current.Message ?? String.Empty).IndexOf("EA_LOCK_TIMEOUT", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// SQL Server 锁句柄
        /// </summary>
        private sealed class MsSqlDatabaseLockHandle : IDatabaseLockHandle
        {
            private readonly IDao dao;
            private readonly string lockKey;
            private readonly bool transactionScoped;
            private bool acquired;

            public MsSqlDatabaseLockHandle(string resourceName, IDao dao, string lockKey, bool transactionScoped)
            {
                ResourceName = resourceName;
                this.dao = dao;
                this.lockKey = lockKey;
                this.transactionScoped = transactionScoped;
                acquired = true;
            }

            public string ResourceName { get; }

            public bool IsAcquired
            {
                get { return acquired; }
            }

            public void Dispose()
            {
                if (!acquired)
                {
                    return;
                }
                acquired = false;
                if (transactionScoped)
                {
                    return;
                }
                try
                {
                    dao.ExecuteSql("EXEC sp_releaseapplock @Resource = N'" + lockKey + "', @LockOwner = 'Session';");
                }
                catch
                {
                    // 连接断开时会话级锁会随连接释放，这里忽略释放异常
                }
            }
        }

        /// <summary>
        /// PostgreSQL/OpenGauss 锁句柄
        /// </summary>
        private sealed class PostgreSqlDatabaseLockHandle : IDatabaseLockHandle
        {
            private readonly IDao dao;
            private readonly int key1;
            private readonly int key2;
            private readonly bool transactionScoped;
            private bool acquired;

            public PostgreSqlDatabaseLockHandle(string resourceName, IDao dao, int key1, int key2, bool transactionScoped)
            {
                ResourceName = resourceName;
                this.dao = dao;
                this.key1 = key1;
                this.key2 = key2;
                this.transactionScoped = transactionScoped;
                acquired = true;
            }

            public string ResourceName { get; }

            public bool IsAcquired
            {
                get { return acquired; }
            }

            public void Dispose()
            {
                if (!acquired)
                {
                    return;
                }
                acquired = false;
                if (transactionScoped)
                {
                    return;
                }
                try
                {
                    dao.ExecuteSql("DO $$ BEGIN PERFORM pg_advisory_unlock(" + key1.ToString(CultureInfo.InvariantCulture) + ", " + key2.ToString(CultureInfo.InvariantCulture) + "); END $$;");
                }
                catch
                {
                    // 连接断开时会话级锁会随连接释放，这里忽略释放异常
                }
            }
        }

        /// <summary>
        /// MySQL 锁句柄
        /// </summary>
        private sealed class MySqlDatabaseLockHandle : IDatabaseLockHandle
        {
            private readonly IDao dao;
            private readonly string lockKey;
            private bool acquired;

            public MySqlDatabaseLockHandle(string resourceName, IDao dao, string lockKey)
            {
                ResourceName = resourceName;
                this.dao = dao;
                this.lockKey = lockKey;
                acquired = true;
            }

            public string ResourceName { get; }

            public bool IsAcquired
            {
                get { return acquired; }
            }

            public void Dispose()
            {
                if (!acquired)
                {
                    return;
                }
                acquired = false;
                try
                {
                    ExecuteScalarSql(dao, "SELECT RELEASE_LOCK('" + lockKey + "')");
                }
                catch
                {
                    // 连接断开时会话级锁会随连接释放，这里忽略释放异常
                }
            }
        }

        /// <summary>
        /// 本地降级锁句柄
        /// </summary>
        private sealed class LocalDatabaseLockHandle : IDatabaseLockHandle
        {
            private readonly object sync;
            private bool acquired;

            public LocalDatabaseLockHandle(string resourceName, object sync)
            {
                ResourceName = resourceName;
                this.sync = sync;
                acquired = true;
            }

            public string ResourceName { get; }

            public bool IsAcquired
            {
                get { return acquired; }
            }

            public void Dispose()
            {
                if (!acquired)
                {
                    return;
                }
                acquired = false;
                Monitor.Exit(sync);
            }
        }
    }
}
