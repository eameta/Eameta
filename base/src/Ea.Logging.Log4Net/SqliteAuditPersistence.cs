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
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Security;

namespace Ea.Logging.Log4Net
{
    /// <summary>
    /// 审核日志的 SQLite 存储
    /// </summary>
    internal sealed class SqliteAuditPersistence : AbstractSqliteLogPersistence
    {
        /// <summary>
        /// 文件前缀
        /// </summary>
        public const string FILE_NAME = "audit";

        /// <summary>
        /// 插入日志的SQL语句
        /// </summary>
        public const string SQL_INSERT = @"INSERT INTO [Log] ([Id], [RunningNumber], [Date], [Thread], [Entity], [DataId], [DataStatus], [Category], [Action], [Result], [Client], [ClientKey], [TargetType], [TargetId], [Quantity], [Duration], [Detail], [ProcessId], [KernelId], [TraceId], [SpanId], [IpAddress], [HttpStatusCode], [IdentityId], [UserKey])
    VALUES (@Id, @RunningNumber, @Date, @Thread, @Entity, @DataId, @DataStatus, @Category, @Action, @Result, @Client, @ClientKey, @TargetType, @TargetId, @Quantity, @Duration, @Detail, @ProcessId, @KernelId, @TraceId, @SpanId, @IpAddress, @HttpStatusCode, @IdentityId, @UserKey)";

        /// <summary>
        /// 清空全部日志的SQL语句
        /// </summary>
        public const string SQL_CLEAR_ALL = @"DELETE FROM [Log];
UPDATE [Info] SET [Counter] = 0;";

        /// <summary>
        /// 创建所有表的SQL语句
        /// </summary>
        public const string SQL_CREATE_TABLES = @"CREATE TABLE [Info] ([Counter] INTEGER NOT NULL);
CREATE TABLE [Log] (
    [Id] GUID PRIMARY KEY NOT NULL,
    [RunningNumber] INTEGER NOT NULL,
    [Date] INTEGER NOT NULL,
    [Thread] NVARCHAR(30) NOT NULL,
    [Entity] INTEGER NOT NULL,
    [DataId] GUID NOT NULL,
    [DataStatus] INTEGER NOT NULL,
    [Category] INTEGER NOT NULL,
    [Action] INTEGER NOT NULL,
    [Result] INTEGER NOT NULL,
    [Client] INTEGER NOT NULL,
    [ClientKey] NVARCHAR(50) NOT NULL,
    [TargetType] NVARCHAR(50) NOT NULL,
    [TargetId] NVARCHAR(200) NOT NULL,
    [Quantity] INTEGER NOT NULL,
    [Duration] INTEGER NOT NULL,
    [Detail] TEXT,
    [ProcessId] INT NOT NULL,
    [KernelId] INTEGER NOT NULL,
    [TraceId] GUID NOT NULL,
    [SpanId] INTEGER NOT NULL,
    [IpAddress] NVARCHAR(50) NOT NULL,
    [HttpStatusCode] INT NOT NULL,
    [IdentityId] GUID NOT NULL,
    [UserKey] NVARCHAR(50) NOT NULL);
CREATE UNIQUE INDEX RunningNumber_Index ON Log (RunningNumber);
CREATE INDEX DataId_Entity_Index ON Log (DataId, Entity);
CREATE INDEX Category_Index ON Log (Category);
CREATE INDEX Action_Index ON Log (Action);
CREATE INDEX Result_Index ON Log (Result);
CREATE INDEX Client_Index ON Log (Client);
CREATE INDEX TargetType_TargetId_Index ON Log (TargetType, TargetId);
CREATE INDEX ProcessId_Index ON Log (ProcessId);
CREATE INDEX TraceId_Index ON Log (TraceId);
CREATE INDEX KernelId_Index ON Log (KernelId);";

        private static readonly string SchemaHash;
        private static readonly string FileNameWithoutExtension;

        /// <summary>
        /// 
        /// </summary>
        static SqliteAuditPersistence()
        {
            SchemaHash = HashUtil.Compute(HashType.Md5, BinaryFormatType.ZBase32, SQL_CREATE_TABLES);
            FileNameWithoutExtension = FILE_NAME + "(" + SchemaHash + ")";
        }

        #region 信息表更新

        /// <summary>
        /// 信息表更新语句
        /// </summary>
        private const string SQL_INFO_UPDATE = @"UPDATE [Info] SET [Counter] = @Counter";

        /// <summary>
        /// 信息表插入语句
        /// </summary>
        private const string SQL_INFO_INSERT = @"INSERT INTO [Info] ([Counter])
    VALUES (@Counter)";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="connection"></param>
        /// <returns></returns>
        internal static RequestInfo GetInfo(IDbConnection connection)
        {
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT * FROM [Info]";
                using (IDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        RequestInfo info = new RequestInfo();
                        info.Counter = reader.GetInt64(reader.GetOrdinal(CommonPersistence.INFO_FIELD_COUNTER));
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
                SetValue(command, CommonPersistence.INFO_FIELD_COUNTER, 0L);
                command.ExecuteNonQuery();
            }

            return new RequestInfo();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="info"></param>
        internal static void SaveInfo(IDbConnection connection, RequestInfo info)
        {
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = SQL_INFO_UPDATE;
                command.CommandType = CommandType.Text;
                AddParameter(command, CommonPersistence.INFO_FIELD_COUNTER, DbType.Int64);
                SetValue(command, CommonPersistence.INFO_FIELD_COUNTER, info.Counter);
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

        /// <summary>
        /// 准备插入日志命令（声明并加入参数）
        /// </summary>
        /// <param name="command"></param>
        public static void PrepareCommand(IDbCommand command)
        {
            AddParameter(command, CommonPersistence.FIELD_ID, DbType.Guid);
            AddParameter(command, CommonPersistence.FIELD_RUNNING_NUMBER, DbType.Int64);
            AddParameter(command, CommonPersistence.FIELD_DATE, DbType.Int64);
            AddParameter(command, CommonPersistence.FIELD_THREAD, DbType.String, CommonPersistence.FIELD_THREAD_LENGTH);
            AddParameter(command, AuditPersistence.FIELD_ENTITY, DbType.Int32);
            AddParameter(command, AuditPersistence.FIELD_DATA_ID, DbType.Guid);
            AddParameter(command, AuditPersistence.FIELD_DATA_STATUS, DbType.Int32);
            AddParameter(command, AuditPersistence.FIELD_CATEGORY, DbType.Int32);
            AddParameter(command, AuditPersistence.FIELD_ACTION, DbType.Int32);
            AddParameter(command, AuditPersistence.FIELD_RESULT, DbType.Int32);
            AddParameter(command, AuditPersistence.FIELD_CLIENT, DbType.Int32);
            AddParameter(command, AuditPersistence.FIELD_CLIENT_KEY, DbType.String, AuditPersistence.FIELD_CLIENT_KEY_LENGTH);
            AddParameter(command, AuditPersistence.FIELD_TARGET_TYPE, DbType.String, AuditPersistence.FIELD_TARGET_TYPE_LENGTH);
            AddParameter(command, AuditPersistence.FIELD_TARGET_ID, DbType.String, AuditPersistence.FIELD_TARGET_ID_LENGTH);
            AddParameter(command, AuditPersistence.FIELD_QUANTITY, DbType.Int32);
            AddParameter(command, AuditPersistence.FIELD_DURATION, DbType.Int64);
            AddParameter(command, AuditPersistence.FIELD_DETAIL, DbType.String, Int32.MaxValue);
            AddParameter(command, CommonPersistence.FIELD_PROCESS_ID, DbType.Int64);
            AddParameter(command, CommonPersistence.FIELD_KERNEL_ID, DbType.Int64);
            AddParameter(command, CommonPersistence.FIELD_TRACE_ID, DbType.Guid);
            AddParameter(command, CommonPersistence.FIELD_SPAN_ID, DbType.Int64);
            AddParameter(command, RequestPersistence.FIELD_IP_ADDRESS, DbType.String, RequestPersistence.FIELD_IP_ADDRESS_LENGTH);
            AddParameter(command, RequestPersistence.FIELD_HTTP_STATUS_CODE, DbType.Int32);
            AddParameter(command, CommonPersistence.FIELD_IDENTITY_ID, DbType.Guid);
            AddParameter(command, CommonPersistence.FIELD_USER_KEY, DbType.String, CommonPersistence.FIELD_USER_KEY_LENGTH);
        }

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
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_THREAD, new StringType(CommonPersistence.FIELD_THREAD_LENGTH)));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_ENTITY, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_DATA_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_DATA_STATUS, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_CATEGORY, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_ACTION, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_RESULT, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_CLIENT, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_CLIENT_KEY, new StringType(AuditPersistence.FIELD_CLIENT_KEY_LENGTH)));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_TARGET_TYPE, new StringType(AuditPersistence.FIELD_TARGET_TYPE_LENGTH)));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_TARGET_ID, new StringType(AuditPersistence.FIELD_TARGET_ID_LENGTH)));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_QUANTITY, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_DURATION, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(AuditPersistence.FIELD_DETAIL, StringType.Max));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_PROCESS_ID, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_KERNEL_ID, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_TRACE_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_SPAN_ID, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_IP_ADDRESS, new StringType(RequestPersistence.FIELD_IP_ADDRESS_LENGTH)));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_HTTP_STATUS_CODE, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_IDENTITY_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_USER_KEY, new StringType(CommonPersistence.FIELD_USER_KEY_LENGTH)));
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
            return entity;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static SqliteAuditPersistence GetInstance(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Kernel.ObjectPool.GetSingletonWithRelease<SqliteAuditPersistence>(delegate (Action releaseHandler)
                {
                    LogProperties properties = EaConfigurationSection.GetCurrent().Log;
                    string filePath = EnsureFilePath(properties.GetDirectoryFullPath());
                    return new SqliteAuditPersistence(runningContext, filePath, releaseHandler);
                });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="backupName"></param>
        /// <returns></returns>
        public static SqliteAuditPersistence GetInstance(IRunningContext runningContext, string backupName)
        {
            if (string.IsNullOrEmpty(backupName))
            {
                return GetInstance(runningContext);
            }

            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            string key = $"{typeof(SqliteAuditPersistence).FullName}.{backupName}";
            return (SqliteAuditPersistence)runningContext.Kernel.ObjectPool.EnsureGet(key, () =>
            {
                LogProperties properties = EaConfigurationSection.GetCurrent().Log;
                string filePath = GetFilePath(properties.GetDirectoryFullPath(), backupName, FileNameWithoutExtension);
                return new SqliteAuditPersistence(runningContext, filePath, null);
            });
        }

        #region 实例方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filePath"></param>
        /// <param name="releaseHandler"></param>
        internal SqliteAuditPersistence(IRunningContext runningContext, string filePath, Action releaseHandler)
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

            AuditFiltercondition auditFiltercondition = (AuditFiltercondition)filtercondition;

            if (auditFiltercondition.EntitySn > 0)
            {
                criteria.Add(VariableExpression.Eq(AuditPersistence.FIELD_ENTITY, auditFiltercondition.EntitySn));
            }

            if (!auditFiltercondition.DataId.IsEmpty)
            {
                criteria.Add(VariableExpression.Eq(AuditPersistence.FIELD_DATA_ID, auditFiltercondition.DataId));
            }

            if (auditFiltercondition.DataStatus != null)
            {
                criteria.Add(VariableExpression.Eq(AuditPersistence.FIELD_DATA_STATUS, (int)auditFiltercondition.DataStatus));
            }

            if (auditFiltercondition.Action != null)
            {
                criteria.Add(VariableExpression.Eq(AuditPersistence.FIELD_ACTION, (int)auditFiltercondition.Action));
            }

            if (auditFiltercondition.Category != null)
            {
                criteria.Add(VariableExpression.Eq(AuditPersistence.FIELD_CATEGORY, (int)auditFiltercondition.Category));
            }

            if (auditFiltercondition.Result != null)
            {
                criteria.Add(VariableExpression.Eq(AuditPersistence.FIELD_RESULT, (int)auditFiltercondition.Result));
            }

            if (auditFiltercondition.Client != null)
            {
                criteria.Add(VariableExpression.Eq(AuditPersistence.FIELD_CLIENT, (int)auditFiltercondition.Client));
            }

            if (!String.IsNullOrEmpty(auditFiltercondition.TargetType))
            {
                criteria.Add(VariableExpression.Eq(AuditPersistence.FIELD_TARGET_TYPE, auditFiltercondition.TargetType));
            }

            if (!String.IsNullOrEmpty(auditFiltercondition.UserKey))
            {
                criteria.Add(VariableExpression.Eq(CommonPersistence.FIELD_USER_KEY, auditFiltercondition.UserKey));
            }
        }

        #endregion
    }
}
