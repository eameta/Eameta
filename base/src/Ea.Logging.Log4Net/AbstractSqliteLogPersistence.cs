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
    internal abstract class AbstractSqliteLogPersistence : SqlitePersistence
    {
        /// <summary>
        /// 
        /// </summary>
        public const string FILE_NAME_EXTENSION = ".db3";

        /// <summary>
        /// 获取所有备份名
        /// </summary>
        /// <returns></returns>
        protected static LogFileInfo[] GetAllBackupFiles(string fileNameWithoutExtension)
        {
            LogProperties properties = EaConfigurationSection.GetCurrent().Log;
            DirectoryInfo dir = new DirectoryInfo(properties.GetDirectoryFullPath());
            FileInfo[] backupFiles = dir.GetFiles(fileNameWithoutExtension + ".*" + FILE_NAME_EXTENSION);
            LogFileInfo[] results = new LogFileInfo[backupFiles.Length];
            int length = fileNameWithoutExtension.Length;
            for (int i = 0; i < backupFiles.Length; i++)
            {
                FileInfo fileInfo = backupFiles[i];
                results[i] = new LogFileInfo(fileInfo.Name.Substring(length + 1, fileInfo.Name.Length - length - 5), fileInfo.LastWriteTime, fileInfo.Length);
            }
            return results;
        }

        #region 备份并清空

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="fileNameWithoutExtension"></param>
        /// <returns></returns>
        private static long ParseRunningNumber(string fileName, string fileNameWithoutExtension)
        {
            string runningNumberString = fileName.Substring(fileNameWithoutExtension.Length + 1, fileName.Length - fileNameWithoutExtension.Length - FILE_NAME_EXTENSION.Length - 1);
            long runningNumber;
            return long.TryParse(runningNumberString, out runningNumber) ? runningNumber : long.MaxValue;
        }

        /// <summary>
        /// 备份并清空
        /// </summary>
        /// <param name="directoryPath"></param>
        /// <param name="fileNameWithoutExtension"></param>
        /// <param name="clearAllSql"></param>
        /// <param name="runningNumber"></param>
        /// <param name="maxSizeRollBackups"></param>
        public static void BackupAndClear(string directoryPath, string fileNameWithoutExtension, string clearAllSql, long runningNumber, int maxSizeRollBackups)
        {
            // 不保留备份
            if (maxSizeRollBackups <= 0)
            {
                return;
            }

            // 删除超量的备份文件
            DirectoryInfo directoryInfo = new DirectoryInfo(directoryPath);
            List<FileInfo> files = new List<FileInfo>(directoryInfo.GetFiles(fileNameWithoutExtension + ".*" + FILE_NAME_EXTENSION));
            files.Sort(delegate (FileInfo file1, FileInfo file2)
            {
                return Comparer<long>.Default.Compare(ParseRunningNumber(file1.Name, fileNameWithoutExtension), ParseRunningNumber(file2.Name, fileNameWithoutExtension));
            });

            if (files.Count >= maxSizeRollBackups)
            {
                int deletingCount = files.Count - maxSizeRollBackups;
                for (int i = 0; i < deletingCount; i++)
                {
                    files[i].Delete();
                }
            }

            // 备份库文件路径
            string sourceFilePath = Path.Combine(directoryPath, string.Concat(fileNameWithoutExtension, FILE_NAME_EXTENSION));
            string backupFilePath = Path.Combine(directoryPath, string.Concat(fileNameWithoutExtension, ".", runningNumber, FILE_NAME_EXTENSION));

            File.Copy(sourceFilePath, backupFilePath);

            using (IDbConnection sourceConnection = CreateConnection())
            {
                sourceConnection.ConnectionString = BuildConnectionString(true, sourceFilePath);
                sourceConnection.Open();

                // 清空来源
                using (IDbCommand clearCommand = sourceConnection.CreateCommand())
                {
                    clearCommand.CommandText = clearAllSql;
                    clearCommand.CommandType = CommandType.Text;
                    clearCommand.ExecuteNonQuery();
                }

                // 收缩空间
                using (IDbCommand vacuumCommand = sourceConnection.CreateCommand())
                {
                    vacuumCommand.CommandText = "VACUUM;";
                    vacuumCommand.CommandType = CommandType.Text;
                    vacuumCommand.ExecuteNonQuery();
                }
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="directoryPath"></param>
        /// <param name="fileNameWithoutExtension"></param>
        /// <param name="createTablesSql"></param>
        /// <returns></returns>
        protected static string EnsureFilePath(string directoryPath, string fileNameWithoutExtension, string createTablesSql)
        {
            string filePath = GetFilePath(directoryPath, null, fileNameWithoutExtension);
            if (!File.Exists(filePath))
            {
                // 创建数据库
                IDbConnection connection = null;
                IDbCommand command = null;
                try
                {
                    connection = CreateConnection();
                    connection.ConnectionString = BuildConnectionString(true, filePath);
                    connection.Open();

                    command = connection.CreateCommand();
                    command.CommandText = createTablesSql;
                    command.CommandType = CommandType.Text;
                    command.ExecuteNonQuery();
                }
                finally
                {
                    if (command != null)
                    {
                        command.Dispose();
                    }
                    if (connection != null)
                    {
                        connection.Close();
                    }
                }
            }
            return filePath;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="directoryPath"></param>
        /// <param name="backupName">备份名</param>
        /// <param name="fileNameWithoutExtension"></param>
        /// <returns></returns>
        protected static string GetFilePath(string directoryPath, string backupName, string fileNameWithoutExtension)
        {
            if (string.IsNullOrEmpty(backupName))
            {
                return Path.Combine(directoryPath, string.Concat(fileNameWithoutExtension, FILE_NAME_EXTENSION));
            }
            else
            {
                return Path.Combine(directoryPath, string.Concat(fileNameWithoutExtension, Formatter.DOT, backupName, FILE_NAME_EXTENSION));
            }
        }

        #region 设置命令参数的值

        /// <summary>
        /// 设置命令参数的值
        /// </summary>
        /// <param name="command"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public static void SetValue(IDbCommand command, string name, object value)
        {
            if (value is Comb)
            {
                ((IDbDataParameter)command.Parameters[name]).Value = ((Comb)value).ToGuid();
            }
            else
            {
                ((IDbDataParameter)command.Parameters[name]).Value = value;
            }
        }

        /// <summary>
        /// 设置命令参数的值
        /// </summary>
        /// <param name="command"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="defaultValue"></param>
        public static void SetValue(IDbCommand command, string name, object value, object defaultValue)
        {
            if (defaultValue is Comb)
            {
                if (value != null)
                {
                    ((IDbDataParameter)command.Parameters[name]).Value = ((Comb)value).ToGuid();
                }
                else
                {
                    ((IDbDataParameter)command.Parameters[name]).Value = ((Comb)defaultValue).ToGuid();
                }
            }
            else
            {
                ((IDbDataParameter)command.Parameters[name]).Value = value ?? defaultValue;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        internal static void AddParameter(IDbCommand command, string name, DbType type)
        {
            IDbDataParameter parameter = CreateParameter(command, name, type);
            command.Parameters.Add(parameter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        internal static void AddParameter(IDbCommand command, string name, DbType type, int size)
        {
            IDbDataParameter parameter = CreateParameter(command, name, type);
            parameter.Size = size;
            command.Parameters.Add(parameter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private static IDbDataParameter CreateParameter(IDbCommand command, string name, DbType type)
        {
            IDbDataParameter parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.DbType = type;
            return parameter;
        }

        #endregion

        private readonly FileSystemWatcher watcher;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entities"></param>
        /// <param name="filePath"></param>
        /// <param name="releaseHandler"></param>
        public AbstractSqliteLogPersistence(IRunningContext runningContext, ICollection<Entity> entities, string filePath, Action releaseHandler)
            : base(runningContext, entities, false, true, filePath)
        {
            if (releaseHandler != null)
            {
                // 文件删除时释放缓存的对象
                string directoryPath = Path.GetDirectoryName(filePath);
                if (!String.IsNullOrEmpty(directoryPath))
                {
                    watcher = new FileSystemWatcher(directoryPath);
                    watcher.Deleted += delegate (object sender, FileSystemEventArgs e)
                    {
                        if (String.Equals(e.FullPath, filePath, StringComparison.InvariantCultureIgnoreCase))
                        {
                            releaseHandler();
                        }
                    };
                    watcher.EnableRaisingEvents = true;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public Edata Get(IRunningContext runningContext, Comb id)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            using (IDao dao = OpenDao(runningContext))
            {
                Edata data = dao.Load(CommonPersistence.ENTITY_NAME, id);
                LoadDetail(dao, data, id);
                return data;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="data"></param>
        /// <param name="id"></param>
        protected virtual void LoadDetail(IDao dao, Edata data, Comb id)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        public Edata First(IRunningContext runningContext, Expression condition)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            using (IDao dao = OpenDao(runningContext))
            {
                ICriteria criteria = dao.CreateCriteria(CommonPersistence.ENTITY_NAME, true)
                    .Add(condition, true);
                return criteria.First();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="filtercondition"></param>
        protected virtual void ProcessFiltercondition(ICriteria criteria, AbstractLogFiltercondition filtercondition)
        {
            if (filtercondition.CurrentRun)
            {
                criteria.Add(VariableExpression.Eq(CommonPersistence.FIELD_KERNEL_ID, LogContext.Current.KernelId));
            }

            if (filtercondition.Start > DateTimeType.Default.MinValue)
            {
                criteria.Add(VariableExpression.Ge(CommonPersistence.FIELD_DATE, filtercondition.Start.Ticks));
            }

            if (filtercondition.End < DateTimeType.Default.MaxValue)
            {
                criteria.Add(VariableExpression.Le(CommonPersistence.FIELD_DATE, filtercondition.End.Ticks));
            }

            if (!filtercondition.TraceId.IsEmpty)
            {
                criteria.Add(VariableExpression.Eq(CommonPersistence.FIELD_TRACE_ID, filtercondition.TraceId));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filtercondition"></param>
        /// <param name="onCriteriaCreated">查询接口创建后事件（用于添加查询条件等等）</param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public List<Edata> List(IRunningContext runningContext, AbstractLogFiltercondition filtercondition, Action<ICriteria> onCriteriaCreated, ref PagingInfo pagingInfo)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            using (IDao dao = OpenDao(runningContext))
            {
                ICriteria criteria = dao.CreateCriteria(CommonPersistence.ENTITY_NAME);
                ProcessFiltercondition(criteria, filtercondition);
                if (string.IsNullOrEmpty(filtercondition.OrderField))
                {
                    criteria.AddOrder(Order.Desc(CommonPersistence.FIELD_RUNNING_NUMBER));
                }
                else
                {
                    criteria.AddOrder(new Order(new VariableExpression(filtercondition.OrderField), !filtercondition.OrderDesc));
                }
                return Inquiry.List(criteria, ref pagingInfo);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Entity GetEntity(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            using (IDao dao = OpenDao(runningContext))
            {
                return dao.EntityConfigurator.Get(CommonPersistence.ENTITY_NAME);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filtercondition"></param>
        /// <param name="runningNumber"></param>
        /// <param name="nextId"></param>
        /// <returns></returns>
        public bool TryGetNext(IRunningContext runningContext, AbstractLogFiltercondition filtercondition, long runningNumber, out Comb nextId)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            using (IDao dao = OpenDao(runningContext))
            {
                ICriteria criteria = dao.CreateCriteria(CommonPersistence.ENTITY_NAME);
                ProcessFiltercondition(criteria, filtercondition);
                criteria.Add(VariableExpression.Gt(CommonPersistence.FIELD_RUNNING_NUMBER, runningNumber))
                    .AddOrder(Order.Asc(CommonPersistence.FIELD_RUNNING_NUMBER))
                    .SetMaxResults(1);
                Edata data = criteria.First();
                if (data == null)
                {
                    nextId = Comb.Empty;
                    return false;
                }
                nextId = data.DataKey.Id;
                return true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filtercondition"></param>
        /// <param name="runningNumber"></param>
        /// <param name="nextId"></param>
        /// <returns></returns>
        public bool TryGetPrevious(IRunningContext runningContext, AbstractLogFiltercondition filtercondition, long runningNumber, out Comb nextId)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            using (IDao dao = OpenDao(runningContext))
            {
                ICriteria criteria = dao.CreateCriteria(CommonPersistence.ENTITY_NAME);
                ProcessFiltercondition(criteria, filtercondition);
                criteria.Add(VariableExpression.Lt(CommonPersistence.FIELD_RUNNING_NUMBER, runningNumber))
                    .AddOrder(Order.Desc(CommonPersistence.FIELD_RUNNING_NUMBER))
                    .SetMaxResults(1);
                Edata data = criteria.First();
                if (data == null)
                {
                    nextId = Comb.Empty;
                    return false;
                }
                nextId = data.DataKey.Id;
                return true;
            }
        }
    }
}