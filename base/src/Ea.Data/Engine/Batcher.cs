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
using System.Data.SqlClient;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Ea.Data.SqlCommand;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class Batcher
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly List<IDataReader> unclosedReaders = new List<IDataReader>();
        private readonly List<IDbCommand> unclosedCommands = new List<IDbCommand>();

        private readonly DaoImpl dao;
        private readonly IDaoFactory factory;
        private readonly DataConfiguration configuration;
        private readonly long logThresholdTicks;

        /// <summary>
        /// 创建 <see cref="Batcher"/> 对象的新实例。
        /// </summary>
        /// <param name="dao">数据操作器</param>
        internal Batcher(DaoImpl dao)
        {
            this.dao = dao;
            factory = dao.Factory;
            configuration = DataConfiguration.GetCurrent(dao.RunningContext.Kernel);
            logThresholdTicks = DateTimeUtil.OneMillisecondTicks * configuration.LogThresholdMilliseconds;
        }

        /// <summary>
        /// 准备 <see cref="IDbCommand"/>对象。
        /// </summary>
        /// <param name="sqlString"></param>
        /// <returns></returns>
        public IDbCommand PrepareCommand(SqlString sqlString)
        {
            return Generate(sqlString);
        }

        /// <summary>
        /// 准备 <see cref="IDbCommand"/> 对象。
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public IDbCommand PrepareCommand(string sql)
        {
            return Generate(sql);
        }

        /// <summary>
        /// 死锁属于并发冲突，降级为数据验证异常，向用户给出友好提示
        /// </summary>
        /// <param name="ex"></param>
        private void ThrowIfDeadlock(DbException ex)
        {
            if (!factory.Driver.IsDeadlock(ex))
            {
                return;
            }

            Logger.Warn($"数据库死锁，已降级为并发冲突提示：{ex.Message}");
            throw new ValidatingException("当前有其他操作正在修改相同的数据，请稍后重试。", ex);
        }

        /// <summary>
        /// 执行命令并生成 <see cref="IDataReader"/>。
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public IDataReader ExecuteReader(IDbCommand command)
        {
            Prepare(command);

            IDataReader reader;
            string commandText = command.CommandText;
            using var al = Log.Sources.Ea.CreateActivity("SqlExecute Reader", System.Diagnostics.ActivityKind.Server);
            Logger.Start(commandText, "SqlExecute", "SqlExecute Reader");
            try
            {
                reader = command.ExecuteReader();
            }
            catch (DbException ex)
            {
                ThrowIfDeadlock(ex);
                Logger.Error(commandText, ex);
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error(commandText, ex);
                throw;
            }
            finally
            {
                //Log.Timeconsuming(Logger, commandText);
                long timeconsuming = Logger.Stop();
                if (configuration.EnableLog && timeconsuming >= logThresholdTicks)
                {
                    Logger.Sql(BuildSql(command), timeconsuming);
                }
            }

            unclosedReaders.Add(reader);

            return reader;
        }

        /// <summary>
        /// 执行 SQL 语句，并返回受影响的行数。
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public int ExecuteNonQuery(IDbCommand command)
        {
            Prepare(command);
            string commandText = command.CommandText;
            Logger.Start(commandText, "SqlExecute", "SqlExecute NonQuery");
            try
            {
                int returnCode = command.ExecuteNonQuery();
                if (Logger.IsDebugEnabled)
                {
                    Logger.DebugFormat("ExecuteNonQuery return {0}.", returnCode);
                }
                return returnCode;
            }
            catch(DbException ex)
            {
                ThrowIfDeadlock(ex);

                // 降级处理违反唯一约束异常，仅作为数据验证异常
                if (factory.Driver.IsUniqueConstraintViolation(ex))
                {
                    throw new ValidatingException("已存在相同数据！", ex);
                }

                Logger.Error(BuildSql(command), ex);
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error(BuildSql(command), ex);
                throw;
            }
            finally
            {
                long timeconsuming = Logger.Stop();
                if (configuration.EnableLog && timeconsuming >= logThresholdTicks)
                {
                    Logger.Sql(BuildSql(command), timeconsuming);
                }
            }
        }

        /// <summary>
        /// 执行查询，并返回查询所返回的结果集中第一行的第一列。忽略额外的列或行。 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public object ExecuteScalar(IDbCommand command)
        {
            Prepare(command);
            string commandText = command.CommandText;
            Logger.Start(commandText, "SqlExecute", "SqlExecute NonQuery");
            try
            {
                object result = command.ExecuteScalar();
                if (Logger.IsDebugEnabled)
                {
                    Logger.DebugFormat("ExecuteScalar return {0}.", result);
                }
                return result;
            }
            catch (DbException ex)
            {
                ThrowIfDeadlock(ex);
                Logger.Error(commandText, ex);
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error(commandText, ex);
                throw;
            }
            finally
            {
                long timeconsuming = Logger.Stop();
                if (configuration.EnableLog && timeconsuming >= logThresholdTicks)
                {
                    Logger.Sql(BuildSql(command), timeconsuming);
                }
            }
        }

        #region 关闭

        /// <summary>
        /// 关闭命令对象
        /// </summary>
        /// <param name="command"></param>
        public void CloseCommand(IDbCommand command)
        {
            CloseQueryCommand(command);
        }

        /// <summary>
        /// 关闭命令对象
        /// </summary>
        /// <param name="command"></param>
        /// <param name="reader"></param>
        public void CloseCommand(IDbCommand command, IDataReader reader)
        {
            CloseQueryCommand(command, reader);
        }

        /// <summary>
        /// 关闭所有命令对象
        /// </summary>
        public void CloseCommands()
        {
            foreach (IDataReader reader in unclosedReaders)
            {
                try
                {
                    reader.Close();
                    reader.Dispose();
                }
                catch (Exception ex)
                {
                    Logger.Warn("Close DataReader error.", ex);
                }
            }
            unclosedReaders.Clear();

            foreach (IDbCommand command in new List<IDbCommand>(unclosedCommands))
            {
                try
                {
                    CloseQueryCommand(command);
                }
                catch (Exception ex)
                {
                    Logger.Warn("Close command error.", ex);
                }
            }
            unclosedCommands.Clear();
        }

        /// <summary>
        /// 生成 <see cref="IDbCommand"/> 对象。
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public IDbCommand Generate(string sql)
        {
            IDbCommand command = factory.Driver.GenerateCommand(sql);
            AddToClose(command);
            return command;
        }

        /// <summary>
        /// 生成 <see cref="IDbCommand"/> 对象。
        /// </summary>
        /// <param name="sqlString"></param>
        /// <returns></returns>
        public IDbCommand Generate(SqlString sqlString)
        {
            IDbCommand command = factory.Driver.GenerateCommand(sqlString);
            AddToClose(command);
            return command;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        private void AddToClose(IDbCommand command)
        {
            unclosedCommands.Add(command);
        }

        /// <summary> 
        /// </summary>
        /// <param name="command"></param>
        /// <param name="reader"></param>
        public void CloseQueryCommand(IDbCommand command, IDataReader reader)
        {
            unclosedCommands.Remove(command);
            if (reader != null)
            {
                unclosedReaders.Remove(reader);
            }
            try
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }
            }
            finally
            {
                CloseQueryCommand(command);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        private void CloseQueryCommand(IDbCommand command)
        {
            unclosedCommands.Remove(command);

            try
            {
                if (command != null)
                {
                    command.Dispose();
                }
            }
            catch (Exception ex)
            {
                Logger.Warn("Command close error.", ex);
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        private void Prepare(IDbCommand command)
        {
            Logger.Start(nameof(Prepare), "SqlExecute", "SqlExecute PrepareCommand");
            try
            {
                command.Connection = dao.Connection;

                // 设置命令超时时间（与连接超时时间保持一致）
                int connectionTimeout = command.Connection.ConnectionTimeout;
                if (connectionTimeout > 0)
                {
                    command.CommandTimeout = connectionTimeout;
                }

                if (dao.Transaction != null)
                {
                    dao.Transaction.Enlist(command);
                }

                if (dao.Factory.Driver.IsSupportPreparingCommand)
                {
                    command.Prepare();
                }
            }
            catch (InvalidOperationException ex)
            {
                Logger.Error(command.CommandText, ex);
                throw;
            }
            finally
            {
                Logger.Stop();
            }
        }

        #region 异步方法

        /// <summary>
        /// 执行命令并生成 <see cref="DbDataReader"/>。
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public async Task<DbDataReader> ExecuteReaderAsync(IDbCommand command)
        {
            DbCommand dbCommand = command as DbCommand;
            if (dbCommand == null)
            {
                throw new NotSupportedException("当前命令对象不支持异步操作");
            }

            await PrepareAsync(dbCommand);

            DbDataReader reader;
            string commandText = dbCommand.CommandText;
            Logger.Start(commandText, "SqlExecute", "SqlExecute Reader");
            try
            {
                reader = await dbCommand.ExecuteReaderAsync();
            }
            catch (DbException ex)
            {
                ThrowIfDeadlock(ex);
                Logger.Error(commandText, ex);
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error(commandText, ex);
                throw;
            }
            finally
            {
                long timeconsuming = Logger.Stop();
                if (configuration.EnableLog && timeconsuming >= logThresholdTicks)
                {
                    Logger.Sql(BuildSql(command), timeconsuming);
                }
            }

            unclosedReaders.Add(reader);

            return reader;
        }

        /// <summary>
        /// 异步执行 SQL 语句，并返回受影响的行数。
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public async Task<int> ExecuteNonQueryAsync(IDbCommand command)
        {
            DbCommand dbCommand = command as DbCommand;
            if (dbCommand == null)
            {
                throw new NotSupportedException("当前命令对象不支持异步操作");
            }

            await PrepareAsync(dbCommand);
            string commandText = dbCommand.CommandText;
            Logger.Start(commandText, "SqlExecute", "SqlExecute NonQuery");
            try
            {
                int returnCode = await dbCommand.ExecuteNonQueryAsync();
                if (Logger.IsDebugEnabled)
                {
                    Logger.DebugFormat("ExecuteNonQuery return {0}.", returnCode);
                }
                return returnCode;
            }
            catch (DbException ex)
            {
                ThrowIfDeadlock(ex);

                // 降级处理违反唯一约束异常，仅作为数据验证异常
                if (factory.Driver.IsUniqueConstraintViolation(ex))
                {
                    throw new ValidatingException("已存在相同数据！", ex);
                }

                Logger.Error(BuildSql(command), ex);
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error(BuildSql(command), ex);
                throw;
            }
            finally
            {
                long timeconsuming = Logger.Stop();
                if (configuration.EnableLog && timeconsuming >= logThresholdTicks)
                {
                    Logger.Sql(BuildSql(command), timeconsuming);
                }
            }
        }

        /// <summary>
        /// 执行查询，并返回查询所返回的结果集中第一行的第一列。忽略额外的列或行。 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public async Task<object> ExecuteScalarAsync(IDbCommand command)
        {
            DbCommand dbCommand = command as DbCommand;
            if (dbCommand == null)
            {
                throw new NotSupportedException("当前命令对象不支持异步操作");
            }

            await PrepareAsync(dbCommand);
            string commandText = dbCommand.CommandText;
            Logger.Start(commandText, "SqlExecute", "SqlExecute NonQuery");
            try
            {
                object result = await dbCommand.ExecuteScalarAsync();
                if (Logger.IsDebugEnabled)
                {
                    Logger.DebugFormat("ExecuteScalar return {0}.", result);
                }
                return result;
            }
            catch (DbException ex)
            {
                ThrowIfDeadlock(ex);
                Logger.Error(commandText, ex);
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error(commandText, ex);
                throw;
            }
            finally
            {
                long timeconsuming = Logger.Stop();
                if (configuration.EnableLog && timeconsuming >= logThresholdTicks)
                {
                    Logger.Sql(BuildSql(command), timeconsuming);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        private async Task PrepareAsync(DbCommand command)
        {
            Logger.Start(nameof(Prepare), "SqlExecute", "SqlExecute PrepareCommand");
            try
            {
                command.Connection = (DbConnection)dao.Connection;

                // 设置命令超时时间（与连接超时时间保持一致）
                int connectionTimeout = command.Connection.ConnectionTimeout;
                if (connectionTimeout > 0)
                {
                    command.CommandTimeout = connectionTimeout;
                }

                if (dao.Transaction != null)
                {
                    dao.Transaction.Enlist(command);
                }

                if (dao.Factory.Driver.IsSupportPreparingCommand)
                {
                    await command.PrepareAsync();
                }
            }
            catch (InvalidOperationException ex)
            {
                Logger.Error(command.CommandText, ex);
                throw;
            }
            finally
            {
                Logger.Stop();
            }
        }

        #endregion

        #region 清理资源

        ///<summary>
        ///执行与释放或重置非托管资源相关的应用程序定义的任务。
        ///</summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 释放非托管资源
        /// </summary>
        /// <param name="disposing">是否释放非托管资源</param>
        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                CloseCommands();
            }
        }

        #endregion

        #region 工具类

        /// <summary>
        /// 根据命令创建Sql语句
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        private static string BuildSql(IDbCommand command)
        {
            StringBuilder builder = new StringBuilder()
                .Append(command.CommandText);

            foreach (IDbDataParameter parameter in command.Parameters)
            {
                builder.AppendLine()
                    .Append(parameter.ParameterName).Append(" = ");
                object value = parameter.Value;
                if (value == null || value is DBNull)
                {
                    builder.Append("<NULL>");
                }
                else
                {
                    builder.Append("(").Append(value.GetType().Name).Append(")");
                    if (value is Decimal || value is Int32 || value is Double)
                    {
                        builder.Append(value);
                    }
                    else
                    {
                        if (value is byte[])
                        {
                            byte[] bytes = (byte[])value;
                            if (bytes.Length <= 80)
                            {
                                builder.Append("b'").Append(Formatter.Binary(BinaryFormatType.Hex, bytes)).Append("'");
                            }
                            else
                            {
                                byte[] before = new byte[40],
                                       after = new byte[40];
                                Array.Copy(bytes, before, 40);
                                Array.Copy(bytes, bytes.Length - 40 + 1, after, 0, 40);
                                builder.Append("b'").Append(Formatter.Binary(BinaryFormatType.Hex, before))
                                    .AppendFormat("..{0}bytes..", bytes.Length - 80).Append(Formatter.Binary(BinaryFormatType.Hex, after)).Append("'");
                            }
                        }
                        else if (value is string)
                        {
                            string valueString = (string)value;
                            if (valueString.Length <= 80)
                            {
                                builder.Append("\"").Append(valueString).Append("\"");
                            }
                            else
                            {
                                builder.Append("\"").Append(valueString.Substring(0, 40)).AppendFormat("..{0}chars..", valueString.Length - 80).Append(valueString.Substring(valueString.Length - 40 + 1)).Append("\"");
                            }
                        }
                        else
                        {
                            builder.Append("\"").Append(value).Append("\"");
                        }
                    }
                }
            }

            return builder.ToString();
        }

        #endregion
    }
}