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
using System.IO;
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Security;

namespace Ea.Logging.Log4Net
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class SqliteLogPersistence : AbstractSqliteLogPersistence
    {
        /// <summary>
        /// 
        /// </summary>
        public const string FILE_NAME = "log";

        /// <summary>
        /// 插入日志的SQL语句
        /// </summary>
        public const string SQL_INSERT = @"INSERT INTO [Log] ([Id], [RunningNumber], [Date], [Thread], [Level], [Logger], [Brief], [Message], [Exception], [Message2], [ProcessId], [KernelId], [ThreadRunId], [TraceId], [SpanId], [IpAddress], [HttpStatusCode], [IdentityId], [UserKey], [ResponderMoldId], [ResponderId], [MetaStoreType], [MetaItemPath], [MetaModelSource], [MetaModelKey], [TimeSpan])
    VALUES (@Id, @RunningNumber, @Date, @Thread, @Level, @Logger, @Brief, @Message, @Exception, @Message2, @ProcessId, @KernelId, @ThreadRunId, @TraceId, @SpanId, @IpAddress, @HttpStatusCode, @IdentityId, @UserKey, @ResponderMoldId, @ResponderId, @MetaStoreType, @MetaItemPath, @MetaModelSource, @MetaModelKey, @TimeSpan)";

        /// <summary>
        /// 清空全部日志的SQL语句
        /// </summary>
        public const string SQL_CLEAR_ALL = @"DELETE FROM [Log];
UPDATE [Info] SET [Counter] = 0, [Error] = 0, [Fatal] = 0;";

        /// <summary>
        /// 创建所有表的SQL语句
        /// </summary>
        public const string SQL_CREATE_TABLES = @"CREATE TABLE [Info] ([Counter] INTEGER NOT NULL, [Error] INT NOT NULL, [Fatal] INT NOT NULL);
CREATE TABLE [Log] (
    [Id] GUID PRIMARY KEY NOT NULL,
    [RunningNumber] INTEGER NOT NULL,
    [Date] INTEGER NOT NULL,
    [Thread] NVARCHAR(30) NOT NULL,
    [Level] INT NOT NULL,
    [Logger] NVARCHAR(255) NOT NULL,
    [Brief] NVARCHAR(200) NOT NULL,
    [Message] TEXT,
    [Exception] TEXT,
    [Message2] TEXT,
    [ProcessId] INT NOT NULL,
    [KernelId] INTEGER NOT NULL,
    [ThreadRunId] INTEGER NOT NULL,
    [TraceId] GUID NOT NULL,
    [SpanId] INTEGER NOT NULL,
    [IpAddress] NVARCHAR(45) NOT NULL,
    [HttpStatusCode] INT NOT NULL,
    [IdentityId] GUID NOT NULL,
    [UserKey] NVARCHAR(50) NOT NULL,
    [ResponderMoldId] GUID NOT NULL,
    [ResponderId] GUID NOT NULL,
    [MetaStoreType] INT NOT NULL,
    [MetaItemPath] NVARCHAR(500) NOT NULL,
    [MetaModelSource] INT NOT NULL,
    [MetaModelKey] NVARCHAR(500) NOT NULL,
    [TimeSpan] INTEGER NOT NULL);
CREATE UNIQUE INDEX RunningNumber_Index ON Log (RunningNumber);
CREATE INDEX ProcessId_Level_Index ON Log (ProcessId, Level);
CREATE INDEX TraceId_Index ON Log (TraceId);
CREATE INDEX KernelId_Level_Index ON Log (KernelId, Level);
CREATE INDEX ThreadRunId_Index ON Log (ThreadRunId);";

        private static readonly string SchemaHash;
        private static readonly string FileNameWithoutExtension;

        /// <summary>
        /// 
        /// </summary>
        static SqliteLogPersistence()
        {
            SchemaHash = HashUtil.Compute(HashType.Md5, BinaryFormatType.ZBase32, SQL_CREATE_TABLES);
            FileNameWithoutExtension = FILE_NAME + "(" + SchemaHash + ")";
        }

        #region 信息表更新

        /// <summary>
        /// 信息表更新语句
        /// </summary>
        private const string SQL_INFO_UPDATE = @"UPDATE [Info] SET [Counter] = @Counter,
[Error] = @Error,
[Fatal] = @Fatal";

        /// <summary>
        /// 信息表插入语句
        /// </summary>
        private const string SQL_INFO_INSERT = @"INSERT INTO [Info] ([Counter], [Error], [Fatal])
    VALUES (@Counter, @Error,  @Fatal)";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="connection"></param>
        /// <returns></returns>
        internal static LogLevelInfo GetInfo(IDbConnection connection)
        {
#if DEBUG
            Debug.AssertIsNotNull(connection);
#endif

            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT * FROM [Info]";
                using (IDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        LogLevelInfo info = new LogLevelInfo();
                        info.Counter = reader.GetInt64(reader.GetOrdinal(CommonPersistence.INFO_FIELD_COUNTER));
                        info.Error = reader.GetInt32(reader.GetOrdinal(LogPersistence.INFO_FIELD_ERROR));
                        info.Fatal = reader.GetInt32(reader.GetOrdinal(LogPersistence.INFO_FIELD_FATAL));
                        return info;
                    }
                }
            }

            // 新增LogInfo
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = SQL_INFO_INSERT;
                command.CommandType = CommandType.Text;

                AddParameter(command, CommonPersistence.INFO_FIELD_COUNTER, DbType.Int64);
                AddParameter(command, LogPersistence.INFO_FIELD_ERROR, DbType.Int32);
                AddParameter(command, LogPersistence.INFO_FIELD_FATAL, DbType.Int32);

                SetValue(command, CommonPersistence.INFO_FIELD_COUNTER, 0L);
                SetValue(command, LogPersistence.INFO_FIELD_ERROR, 0);
                SetValue(command, LogPersistence.INFO_FIELD_FATAL, 0);

                command.ExecuteNonQuery();
            }

            return new LogLevelInfo();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="info"></param>
        internal static void SaveInfo(IDbConnection connection, LogLevelInfo info)
        {
#if DEBUG
            Debug.AssertIsNotNull(connection);
            Debug.AssertIsNotNull(info);
#endif

            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = SQL_INFO_UPDATE;
                command.CommandType = CommandType.Text;

                AddParameter(command, CommonPersistence.INFO_FIELD_COUNTER, DbType.Int64);
                AddParameter(command, LogPersistence.INFO_FIELD_ERROR, DbType.Int32);
                AddParameter(command, LogPersistence.INFO_FIELD_FATAL, DbType.Int32);

                SetValue(command, CommonPersistence.INFO_FIELD_COUNTER, info.Counter);
                SetValue(command, LogPersistence.INFO_FIELD_ERROR, info.Error);
                SetValue(command, LogPersistence.INFO_FIELD_FATAL, info.Fatal);

                command.ExecuteNonQuery();
            }
        }

        #endregion

        #region 静态帮助方法

        /// <summary>
        /// 获取所有备份名
        /// </summary>
        /// <returns></returns>
        public static LogFileInfo[] GetAllBackupFiles()
        {
            return GetAllBackupFiles(FileNameWithoutExtension);
        }

        #region 备份并清空

        /// <summary>
        /// 备份并清空
        /// </summary>
        /// <param name="directoryPath"></param>
        /// <param name="runningNumber"></param>
        /// <param name="maxSizeRollBackups"></param>
        public static void BackupAndClear(string directoryPath, long runningNumber, int maxSizeRollBackups)
        {
            BackupAndClear(directoryPath, FileNameWithoutExtension, SQL_CLEAR_ALL, runningNumber, maxSizeRollBackups);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="directoryPath"></param>
        /// <returns></returns>
        private static string EnsureFilePath(string directoryPath)
        {
            return EnsureFilePath(directoryPath, FileNameWithoutExtension, SQL_CREATE_TABLES);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="directoryPath"></param>
        /// <returns></returns>
        public static string BuildConnectionString(string directoryPath)
        {
            return BuildConnectionString(true, EnsureFilePath(directoryPath));
        }

        #region 准备插入日志命令（声明并加入参数）

        /// <summary>
        /// 准备插入日志命令（声明并加入参数）
        /// </summary>
        /// <param name="command"></param>
        public static void PrepareCommand(IDbCommand command)
        {
            AddParameter(command, CommonPersistence.FIELD_ID, DbType.Guid);
            AddParameter(command, CommonPersistence.FIELD_RUNNING_NUMBER, DbType.Int64);
            AddParameter(command, CommonPersistence.FIELD_DATE, DbType.Int64);
            AddParameter(command, CommonPersistence.FIELD_THREAD, DbType.String, LogPersistence.FIELD_THREAD_LENGTH);
            AddParameter(command, LogPersistence.FIELD_LEVEL, DbType.Int32);
            AddParameter(command, LogPersistence.FIELD_LOGGER, DbType.String, LogPersistence.FIELD_LOGGER_LENGTH);
            AddParameter(command, LogPersistence.FIELD_BRIEF, DbType.String, LogPersistence.FIELD_BRIEF_LENGTH);
            AddParameter(command, LogPersistence.FIELD_MESSAGE, DbType.String, Int32.MaxValue);
            AddParameter(command, LogPersistence.FIELD_EXCEPTION, DbType.String, Int32.MaxValue);
            AddParameter(command, LogPersistence.FIELD_MESSAGE2, DbType.String, Int32.MaxValue);
            AddParameter(command, CommonPersistence.FIELD_PROCESS_ID, DbType.Int32);
            AddParameter(command, LogPersistence.FIELD_THREAD_RUN_ID, DbType.Int64);
            AddParameter(command, CommonPersistence.FIELD_KERNEL_ID, DbType.Int64);
            AddParameter(command, CommonPersistence.FIELD_TRACE_ID, DbType.Guid);
            AddParameter(command, CommonPersistence.FIELD_SPAN_ID, DbType.Int64);
            AddParameter(command, LogPersistence.FIELD_IP_ADDRESS, DbType.String, LogPersistence.FIELD_IP_ADDRESS_LENGTH);
            AddParameter(command, LogPersistence.FIELD_HTTP_STATUS_CODE, DbType.Int32);
            AddParameter(command, CommonPersistence.FIELD_IDENTITY_ID, DbType.Guid);
            AddParameter(command, CommonPersistence.FIELD_USER_KEY, DbType.String, CommonPersistence.FIELD_USER_KEY_LENGTH);
            AddParameter(command, LogPersistence.FIELD_RESPONDER_MOLD_ID, DbType.Guid);
            AddParameter(command, LogPersistence.FIELD_RESPONDER_ID, DbType.Guid);
            AddParameter(command, LogPersistence.FIELD_META_STORE_TYPE, DbType.Int32);
            AddParameter(command, LogPersistence.FIELD_META_ITEM_PATH, DbType.String, LogPersistence.FIELD_META_MODEL_KEY_LENGTH);
            AddParameter(command, LogPersistence.FIELD_META_MODEL_SOURCE, DbType.Int32);
            AddParameter(command, LogPersistence.FIELD_META_MODEL_KEY, DbType.String, LogPersistence.FIELD_META_MODEL_KEY_LENGTH);
            AddParameter(command, LogPersistence.FIELD_TIME_SPAN, DbType.Int64);
        }

        #endregion

        #region 创建实体

        /// <summary>
        /// 创建实体
        /// </summary>
        /// <returns></returns>
        internal static ICollection<Entity> GetEntities()
        {
            return new Entity[] { CreateLogEntity(), CreateInfoEntity() };
        }

        /// <summary>
        /// 创建日志表实体
        /// </summary>
        /// <returns></returns>
        private static Entity CreateLogEntity()
        {
            Entity entity = new Entity();
            entity.Name = CommonPersistence.ENTITY_NAME;
            entity.Sn = 1;
            entity.Writable = true;
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_RUNNING_NUMBER, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_DATE, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_THREAD, new StringType(LogPersistence.FIELD_THREAD_LENGTH)));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_LEVEL, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_LOGGER, new StringType(LogPersistence.FIELD_LOGGER_LENGTH)));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_BRIEF, new StringType(LogPersistence.FIELD_BRIEF_LENGTH)));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_MESSAGE, StringType.Max));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_EXCEPTION, StringType.Max));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_MESSAGE2, StringType.Max));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_PROCESS_ID, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_KERNEL_ID, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_THREAD_RUN_ID, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_TRACE_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_SPAN_ID, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_IP_ADDRESS, new StringType(LogPersistence.FIELD_IP_ADDRESS_LENGTH)));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_HTTP_STATUS_CODE, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_IDENTITY_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_USER_KEY, new StringType(CommonPersistence.FIELD_USER_KEY_LENGTH)));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_RESPONDER_MOLD_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_RESPONDER_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_META_STORE_TYPE, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_META_ITEM_PATH, new StringType(LogPersistence.FIELD_META_MODEL_KEY_LENGTH)));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_META_MODEL_SOURCE, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_META_MODEL_KEY, new StringType(LogPersistence.FIELD_META_MODEL_KEY_LENGTH)));
            entity.Fields.Add(EntityField.Create(LogPersistence.FIELD_TIME_SPAN, Int64Type.Default));
            entity.IdFieldName = CommonPersistence.FIELD_ID;
            entity.IdField = entity.Fields[CommonPersistence.FIELD_ID];
            return entity;
        }

        /// <summary>
        /// 创建信息表实体
        /// </summary>
        /// <returns></returns>
        private static Entity CreateInfoEntity()
        {
            Entity entity = new Entity();
            entity.Name = CommonPersistence.ENTITY_INFO;
            entity.Sn = 2;
            entity.Writable = true;
            entity.Fields.Add(EntityField.Create(CommonPersistence.INFO_FIELD_COUNTER, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(LogPersistence.INFO_FIELD_ERROR, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(LogPersistence.INFO_FIELD_FATAL, Int32Type.Default));
            return entity;
        }

        #endregion

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static SqliteLogPersistence GetInstance(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Kernel.ObjectPool.GetSingletonWithRelease<SqliteLogPersistence>(delegate (Action releaseHandler)
                {
                    LogProperties properties = EaConfigurationSection.GetCurrent().Log;
                    string filePath = EnsureFilePath(properties.GetDirectoryFullPath());
                    return new SqliteLogPersistence(runningContext, filePath, releaseHandler);
                });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="backupName"></param>
        /// <returns></returns>
        public static SqliteLogPersistence GetInstance(IRunningContext runningContext, string backupName)
        {
            if (string.IsNullOrEmpty(backupName))
            {
                return GetInstance(runningContext);
            }

            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            string key = $"{typeof(SqliteLogPersistence).FullName}.{backupName}";
            return (SqliteLogPersistence)runningContext.Kernel.ObjectPool.EnsureGet(key, () =>
            {
                LogProperties properties = EaConfigurationSection.GetCurrent().Log;
                string filePath = GetFilePath(properties.GetDirectoryFullPath(), backupName, FileNameWithoutExtension);
                return new SqliteLogPersistence(runningContext, filePath, null);
            });
        }

        #region 实例方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filePath"></param>
        /// <param name="releaseHandler"></param>
        internal SqliteLogPersistence(IRunningContext runningContext, string filePath, Action releaseHandler)
            : base(runningContext, GetEntities(), filePath, releaseHandler)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="filtercondition"></param>
        protected override void ProcessFiltercondition(ICriteria criteria, AbstractLogFiltercondition filtercondition)
        {
            base.ProcessFiltercondition(criteria, filtercondition);

            LogFiltercondition logFiltercondition = (LogFiltercondition)filtercondition;

            if (!logFiltercondition.IsAllLevel())
            {
                Expression or = null;
                if (logFiltercondition.DebugLevel)
                {
                    or = VariableExpression.Eq(LogPersistence.FIELD_LEVEL, (int)LogLevel.DEBUG);
                }
                if (logFiltercondition.InfoLevel)
                {
                    or = Expression.Or(or, VariableExpression.Eq(LogPersistence.FIELD_LEVEL, (int)LogLevel.INFO));
                }
                if (logFiltercondition.WarnLevel)
                {
                    or = Expression.Or(or, VariableExpression.Eq(LogPersistence.FIELD_LEVEL, (int)LogLevel.WARN));
                }
                if (logFiltercondition.ErrorLevel)
                {
                    or = Expression.Or(or, VariableExpression.Eq(LogPersistence.FIELD_LEVEL, (int)LogLevel.ERROR));
                }
                if (logFiltercondition.FatalLevel)
                {
                    or = Expression.Or(or, VariableExpression.Eq(LogPersistence.FIELD_LEVEL, (int)LogLevel.FATAL));
                }

                if (or == null)
                {
                    criteria.Nothing(true);
                    return;
                }

                criteria.Add(or);
            }

            if (!String.IsNullOrEmpty(logFiltercondition.Brief))
            {
                criteria.Add(new LikeExpression(LogPersistence.FIELD_BRIEF, LikeMatchMode.Any, logFiltercondition.Brief));
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public LogLevelInfo GetInfo(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            using (IDao dao = OpenDao(runningContext))
            {
                ICriteria criteria = dao.CreateCriteria(CommonPersistence.ENTITY_INFO);
                Edata data = criteria.UniqueResult();
                if (data == null)
                {
                    return new LogLevelInfo();
                }

                LogLevelInfo info = new LogLevelInfo();
                info.Counter = data.GetInt64(CommonPersistence.INFO_FIELD_COUNTER);
                info.Error = data.GetInt32(LogPersistence.INFO_FIELD_ERROR);
                info.Fatal = data.GetInt32(LogPersistence.INFO_FIELD_FATAL);
                return info;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InitializeInfo(IRunningContext runningContext)
        {
            using (IDao dao = OpenDao(runningContext))
            {
                ICriteria criteria = dao.CreateCriteria(CommonPersistence.ENTITY_INFO);
                if (criteria.GetRecordCount() > 0)
                {
                    return;
                }

                Edata data = new Edata(dao.EntityConfigurator.Get(CommonPersistence.ENTITY_INFO));
                data[CommonPersistence.INFO_FIELD_COUNTER] = 0L;
                data[LogPersistence.INFO_FIELD_ERROR] = 0;
                data[LogPersistence.INFO_FIELD_FATAL] = 0;
                dao.Save(data);
            }
        }

        #endregion
    }
}