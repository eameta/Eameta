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
    /// 
    /// </summary>
    internal sealed class SqliteRequestPersistence : AbstractSqliteLogPersistence
    {
        /// <summary>
        /// 
        /// </summary>
        public const string FILE_NAME = "request";

        /// <summary>
        /// 插入日志的SQL语句
        /// </summary>
        public const string SQL_INSERT = @"INSERT INTO [Log] ([Id], [RunningNumber], [Date], [Thread], [Method], [Path], [UserAgent], [ProcessId], [KernelId], [TraceId], [SpanId], [IpAddress], [HttpStatusCode], [IdentityId], [UserKey], [ResponderMoldId], [ResponderId], [TimeSpan])
    VALUES (@Id, @RunningNumber, @Date, @Thread, @Method, @Path, @UserAgent, @ProcessId, @KernelId, @TraceId, @SpanId, @IpAddress, @HttpStatusCode, @IdentityId, @UserKey, @ResponderMoldId, @ResponderId, @TimeSpan)";

        /// <summary>
        /// 插入日志的SQL语句
        /// </summary>
        public const string SQL_DETAIL_INSERT = @"INSERT INTO [LogDetail] ([Id], [Request], [Response]) VALUES (@Id, @Request, @Response)";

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
    [Method] NVARCHAR(30) NOT NULL,
    [Path] NVARCHAR(500) NOT NULL,
    [UserAgent] NVARCHAR(200) NOT NULL,
    [ProcessId] INT NOT NULL,
    [KernelId] INTEGER NOT NULL,
    [TraceId] GUID NOT NULL,
    [SpanId] INTEGER NOT NULL,
    [IpAddress] NVARCHAR(45) NOT NULL,
    [HttpStatusCode] INT NOT NULL,
    [IdentityId] GUID NOT NULL,
    [UserKey] NVARCHAR(50) NOT NULL,
    [ResponderMoldId] GUID NOT NULL,
    [ResponderId] GUID NOT NULL,
    [TimeSpan] INTEGER NOT NULL);
CREATE TABLE [LogDetail] (
    [Id] GUID PRIMARY KEY NOT NULL,
    [Request] TEXT,
    [Response] TEXT);
CREATE UNIQUE INDEX RunningNumber_Index ON Log (RunningNumber);
CREATE INDEX Path_Method_Index ON Log (Path, Method);
CREATE INDEX ProcessId_Index ON Log (ProcessId);
CREATE INDEX TraceId_Index ON Log (TraceId);
CREATE INDEX SpanId_Index ON Log (SpanId);
CREATE INDEX KernelId_Index ON Log (KernelId);";

        private static readonly string SchemaHash;
        private static readonly string FileNameWithoutExtension;

        /// <summary>
        /// 
        /// </summary>
        static SqliteRequestPersistence()
        {
            SchemaHash = HashUtil.Compute(HashType.Md5, BinaryFormatType.ZBase32, SQL_CREATE_TABLES);
            FileNameWithoutExtension = FILE_NAME + "(" + SchemaHash + ")";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="data"></param>
        /// <param name="id"></param>
        protected override void LoadDetail(IDao dao, Edata data, Comb id)
        {
            Edata detail = dao.Load(CommonPersistence.ENTITY_DETAIL_NAME, id);
            data[RequestPersistence.FIELD_REQUEST] = detail[RequestPersistence.FIELD_REQUEST];
            data[RequestPersistence.FIELD_RESPONSE] = detail[RequestPersistence.FIELD_RESPONSE];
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
#if DEBUG
            Debug.AssertIsNotNull(connection);
            Debug.AssertIsNotNull(info);
#endif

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
            AddParameter(command, CommonPersistence.FIELD_THREAD, DbType.String, CommonPersistence.FIELD_THREAD_LENGTH);
            AddParameter(command, RequestPersistence.FIELD_METHOD, DbType.String, RequestPersistence.FIELD_METHOD_LENGTH);
            AddParameter(command, RequestPersistence.FIELD_PATH, DbType.String, RequestPersistence.FIELD_PATH_LENGTH);
            AddParameter(command, RequestPersistence.FIELD_USER_AGENT, DbType.String, RequestPersistence.FIELD_USER_AGENT_LENGTH);
            AddParameter(command, CommonPersistence.FIELD_PROCESS_ID, DbType.Int64);
            AddParameter(command, CommonPersistence.FIELD_KERNEL_ID, DbType.Int64);
            AddParameter(command, CommonPersistence.FIELD_TRACE_ID, DbType.Guid);
            AddParameter(command, CommonPersistence.FIELD_SPAN_ID, DbType.Int64);
            AddParameter(command, RequestPersistence.FIELD_IP_ADDRESS, DbType.String, RequestPersistence.FIELD_IP_ADDRESS_LENGTH);
            AddParameter(command, RequestPersistence.FIELD_HTTP_STATUS_CODE, DbType.Int32);
            AddParameter(command, CommonPersistence.FIELD_IDENTITY_ID, DbType.Guid);
            AddParameter(command, CommonPersistence.FIELD_USER_KEY, DbType.String, CommonPersistence.FIELD_USER_KEY_LENGTH);
            AddParameter(command, RequestPersistence.FIELD_RESPONDER_MOLD_ID, DbType.Guid);
            AddParameter(command, RequestPersistence.FIELD_RESPONDER_ID, DbType.Guid);
            AddParameter(command, RequestPersistence.FIELD_TIME_SPAN, DbType.Int64);
        }

        /// <summary>
        /// 准备插入日志命令（声明并加入参数）
        /// </summary>
        /// <param name="command"></param>
        public static void PrepareDetailCommand(IDbCommand command)
        {
            AddParameter(command, CommonPersistence.FIELD_ID, DbType.Guid);
            AddParameter(command, RequestPersistence.FIELD_REQUEST, DbType.String, Int32.MaxValue);
            AddParameter(command, RequestPersistence.FIELD_RESPONSE, DbType.String, Int32.MaxValue);
        }

        #endregion

        #region 创建实体

        /// <summary>
        /// 创建实体
        /// </summary>
        /// <returns></returns>
        internal static ICollection<Entity> GetEntities()
        {
            return new Entity[] { CreateLogEntity(), CreateLogDetailEntity(), CreateInfoEntity() };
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
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_METHOD, new StringType(RequestPersistence.FIELD_METHOD_LENGTH)));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_PATH, new StringType(RequestPersistence.FIELD_PATH_LENGTH)));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_USER_AGENT, new StringType(RequestPersistence.FIELD_USER_AGENT_LENGTH)));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_PROCESS_ID, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_KERNEL_ID, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_TRACE_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_SPAN_ID, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_IP_ADDRESS, new StringType(RequestPersistence.FIELD_IP_ADDRESS_LENGTH)));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_HTTP_STATUS_CODE, Int32Type.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_IDENTITY_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_USER_KEY, new StringType(CommonPersistence.FIELD_USER_KEY_LENGTH)));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_RESPONDER_MOLD_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_RESPONDER_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_TIME_SPAN, Int64Type.Default));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_REQUEST, StringType.Max));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_RESPONSE, StringType.Max));
            entity.IdFieldName = CommonPersistence.FIELD_ID;
            entity.IdField = entity.Fields[CommonPersistence.FIELD_ID];
            return entity;
        }

        /// <summary>
        /// 创建日志详情表实体
        /// </summary>
        /// <returns></returns>
        private static Entity CreateLogDetailEntity()
        {
            Entity entity = new Entity();
            entity.Name = CommonPersistence.ENTITY_DETAIL_NAME;
            entity.Sn = 2;
            entity.Writable = true;
            entity.Fields.Add(EntityField.Create(CommonPersistence.FIELD_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_REQUEST, StringType.Max));
            entity.Fields.Add(EntityField.Create(RequestPersistence.FIELD_RESPONSE, StringType.Max));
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
            entity.Sn = 3;
            entity.Writable = true;
            entity.Fields.Add(EntityField.Create(CommonPersistence.INFO_FIELD_COUNTER, Int64Type.Default));
            return entity;
        }

        #endregion

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static SqliteRequestPersistence GetInstance(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Kernel.ObjectPool.GetSingletonWithRelease<SqliteRequestPersistence>(delegate (Action releaseHandler)
                {
                    LogProperties properties = EaConfigurationSection.GetCurrent().Log;
                    string filePath = EnsureFilePath(properties.GetDirectoryFullPath());
                    return new SqliteRequestPersistence(runningContext, filePath, releaseHandler);
                });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="backupName"></param>
        /// <returns></returns>
        public static SqliteRequestPersistence GetInstance(IRunningContext runningContext, string backupName)
        {
            if (string.IsNullOrEmpty(backupName))
            {
                return GetInstance(runningContext);
            }

            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            string key = $"{typeof(SqliteRequestPersistence).FullName}.{backupName}";
            return (SqliteRequestPersistence)runningContext.Kernel.ObjectPool.EnsureGet(key, () =>
            {
                LogProperties properties = EaConfigurationSection.GetCurrent().Log;
                string filePath = GetFilePath(properties.GetDirectoryFullPath(), backupName, FileNameWithoutExtension);
                return new SqliteRequestPersistence(runningContext, filePath, null);
            });
        }

        #region 实例方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filePath"></param>
        /// <param name="releaseHandler"></param>
        internal SqliteRequestPersistence(IRunningContext runningContext, string filePath, Action releaseHandler)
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

            RequestFiltercondition requestFiltercondition = (RequestFiltercondition)filtercondition;

            if (requestFiltercondition.StatusCode >= 0)
            {
                criteria.Add(VariableExpression.Eq(RequestPersistence.FIELD_HTTP_STATUS_CODE, requestFiltercondition.StatusCode));
            }

            if (!string.IsNullOrEmpty(requestFiltercondition.Method))
            {
                criteria.Add(VariableExpression.Eq(RequestPersistence.FIELD_METHOD, requestFiltercondition.Method));
            }

            if (!String.IsNullOrEmpty(requestFiltercondition.Path))
            {
                criteria.Add(new LikeExpression(RequestPersistence.FIELD_PATH, LikeMatchMode.Any, requestFiltercondition.Path));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public RequestInfo GetInfo(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            using (IDao dao = OpenDao(runningContext))
            {
                ICriteria criteria = dao.CreateCriteria(CommonPersistence.ENTITY_INFO);
                Edata data = criteria.UniqueResult();
                if (data == null)
                {
                    return new RequestInfo();
                }

                RequestInfo info = new RequestInfo();
                info.Counter = data.GetInt64(CommonPersistence.INFO_FIELD_COUNTER);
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
                dao.Save(data);
            }
        }

        #endregion
    }
}