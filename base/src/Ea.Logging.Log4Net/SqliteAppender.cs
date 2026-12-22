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
using System.Diagnostics;
using System.Text;
using Ea.Data;
using log4net.Appender;
using log4net.Core;
using log4net.Util;

namespace Ea.Logging.Log4Net
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SqliteAppender : BufferingAppenderSkeleton
    {
        private const int MIN_SIZE = 500;

        private int invokeSendBufferCount;
        private int invokeSendFromBufferCount;
        private int invokeFilterEventCount;
        private int invokePreAppendCheckCount;
        private int invokeAppendCount;
        private int invokeBatchAppendCount;
        private int logCount;
        private long totalTicks;

        private int maximumSize = 1000;
        private int maxSizeRollBackups = 5;
        private int auditMaximumSize = 5000000;
        private int auditMaxSizeRollBackups = 24;

        private List<string> exceptions = new List<string>();

        /// <summary>
        /// 最大日志数量（不得设置小于10000）
        /// </summary>
        public int MaximumSize
        {
            get { return maximumSize; }
            set { maximumSize = Math.Max(value, MIN_SIZE); }
        }

        /// <summary>
        /// 最大滚动备份数量
        /// </summary>
        public int MaxSizeRollBackups
        {
            get { return maxSizeRollBackups; }
            set { maxSizeRollBackups = Math.Max(value, 0); }
        }

        /// <summary>
        /// 审核日志最大数量（默认 500 万条，按容量满足不少于 6 个月留存）
        /// </summary>
        public int AuditMaximumSize
        {
            get { return auditMaximumSize; }
            set { auditMaximumSize = Math.Max(value, MIN_SIZE); }
        }

        /// <summary>
        /// 审核日志最大滚动备份数量（默认 24 份，按月归档）
        /// </summary>
        public int AuditMaxSizeRollBackups
        {
            get { return auditMaxSizeRollBackups; }
            set { auditMaxSizeRollBackups = Math.Max(value, 0); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loggingEvent"></param>
        /// <returns></returns>
        protected override bool FilterEvent(LoggingEvent loggingEvent)
        {
            invokeFilterEventCount++;
            return base.FilterEvent(loggingEvent);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override bool PreAppendCheck()
        {
            invokePreAppendCheckCount++;
            return base.PreAppendCheck();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loggingEvent"></param>
        protected override void Append(LoggingEvent loggingEvent)
        {
            invokeAppendCount++;

            try
            {
                base.Append(loggingEvent);
            }
            catch (Exception ex)
            {
                exceptions.Add(EaException.MessageAndStack(ex));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loggingEvents"></param>
        protected override void Append(LoggingEvent[] loggingEvents)
        {
            invokeBatchAppendCount += loggingEvents.Length;
            base.Append(loggingEvents);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstLoggingEvent"></param>
        /// <param name="buffer"></param>
        protected override void SendFromBuffer(LoggingEvent firstLoggingEvent, CyclicBuffer buffer)
        {
            invokeSendFromBufferCount++;
            base.SendFromBuffer(firstLoggingEvent, buffer);
        }

        /// <summary>
        /// 准备数据连接和数据命令
        /// </summary>
        /// <param name="eaLogProperties"></param>
        /// <param name="connection"></param>
        /// <param name="command"></param>
        private static void Prepare(LogProperties eaLogProperties, out IDbConnection connection, out IDbCommand command)
        {
            string connectionString = SqliteLogPersistence.BuildConnectionString(eaLogProperties.GetDirectoryFullPath());
            connection = SqlitePersistence.CreateConnection();
            connection.ConnectionString = connectionString;
            connection.Open();

            command = connection.CreateCommand();
            command.CommandText = SqliteLogPersistence.SQL_INSERT;
            command.CommandType = CommandType.Text;
            SqliteLogPersistence.PrepareCommand(command);
            command.Prepare();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="events"></param>
        protected override void SendBuffer(LoggingEvent[] events)
        {
            // 禁用日志记录
            LogContext.SetIsDebugIgnore(true);

            invokeSendBufferCount++;

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            LogProperties eaLogProperties = EaConfigurationSection.GetCurrent().Log;
            LogLevelInfo info = null;
            long lastRunningNumber = 0L;

            IDbConnection connection;
            IDbCommand command;
            Prepare(eaLogProperties, out connection, out command);

            List<LoggingEvent> requests = new List<LoggingEvent>();
            List<LoggingEvent> performances = new List<LoggingEvent>();
            List<LoggingEvent> audits = new List<LoggingEvent>();
            List<LoggingEvent> sqls = new List<LoggingEvent>();
            try
            {
                info = SqliteLogPersistence.GetInfo(connection);
                using (IDbTransaction transaction = connection.BeginTransaction())
                {
                    foreach (LoggingEvent loggingEvent in events)
                    {
                        LoggingEventData data = loggingEvent.GetLoggingEventData();
                        PropertiesDictionary properties = data.Properties;
                        lastRunningNumber = LogContext.NextRunningNumber();

                        // 本条日志不写入（特殊指定某条调试日志忽略）
                        if (data.Level == Level.Debug && GetProperty(properties, LogContext.PROPERTY_IS_IGNORE_DEBUG, false))
                        {
                            continue;
                        }

                        if (properties.Contains(RequestPersistence.FIELD_PATH))
                        {
                            // 请求日志
                            requests.Add(loggingEvent);
                            continue;
                        }
                        else if (properties.Contains(PerformancePersistence.FIELD_SPANS))
                        {
                            // 性能日志
                            performances.Add(loggingEvent);
                            continue;
                        }
                        else if (properties.Contains(SqlPersistence.FIELD_SQL))
                        {
                            // SQL日志
                            sqls.Add(loggingEvent);
                            continue;
                        }
                        else if (properties.Contains(AuditPersistence.FIELD_ACTION))
                        {
                            // 审核日志
                            audits.Add(loggingEvent);
                            continue;
                        }

                        SetInfo(info, data.Level);

                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_ID, Comb.NewComb());
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_RUNNING_NUMBER, lastRunningNumber);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_DATE, data.TimeStampUtc.ToLocalTime().Ticks);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_THREAD, data.ThreadName);
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_LEVEL, (int)Log4NetLogger.ToLogLevel(data.Level));
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_LOGGER, data.LoggerName);
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_BRIEF, data.Message);
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_MESSAGE, data.Message);
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_EXCEPTION, data.ExceptionString);

                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_MESSAGE2, GetProperty(properties, LogPersistence.FIELD_MESSAGE2, String.Empty));
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_PROCESS_ID, GetProperty(properties, CommonPersistence.FIELD_PROCESS_ID, 0));
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_KERNEL_ID, GetProperty(properties, CommonPersistence.FIELD_KERNEL_ID, 0L));
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_THREAD_RUN_ID, GetProperty(properties, LogPersistence.FIELD_THREAD_RUN_ID, 0L));
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_TRACE_ID, GetProperty(properties, CommonPersistence.PROPERTY_TRACE_ID, Comb.Empty));
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_SPAN_ID, GetProperty(properties, CommonPersistence.PROPERTY_SPAN_ID, 0L));
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_IP_ADDRESS, GetProperty(properties, LogPersistence.FIELD_IP_ADDRESS, String.Empty));
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_HTTP_STATUS_CODE, GetProperty(properties, LogPersistence.FIELD_HTTP_STATUS_CODE, 0));
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_IDENTITY_ID, GetProperty(properties, CommonPersistence.FIELD_IDENTITY_ID, Comb.Empty));
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_USER_KEY, GetProperty(properties, CommonPersistence.FIELD_USER_KEY, String.Empty));
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_RESPONDER_MOLD_ID, GetProperty(properties, LogPersistence.FIELD_RESPONDER_MOLD_ID, Comb.Empty));
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_RESPONDER_ID, GetProperty(properties, LogPersistence.FIELD_RESPONDER_ID, Comb.Empty));

                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_META_STORE_TYPE, GetProperty(properties, LogPersistence.FIELD_META_STORE_TYPE, 0));
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_META_ITEM_PATH, GetProperty(properties, LogPersistence.FIELD_META_ITEM_PATH, String.Empty));
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_META_MODEL_SOURCE, GetProperty(properties, LogPersistence.FIELD_META_MODEL_SOURCE, 0));
                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_META_MODEL_KEY, GetProperty<MetaModelKey>(properties, LogPersistence.FIELD_META_MODEL_KEY, null)?.ToString(), string.Empty);

                        AbstractSqliteLogPersistence.SetValue(command, LogPersistence.FIELD_TIME_SPAN, GetProperty(properties, LogPersistence.FIELD_TIME_SPAN, 0L));

                        command.ExecuteNonQuery();
                    }

                    SqliteLogPersistence.SaveInfo(connection, info);
                    transaction.Commit();
                }
            }
            catch(Exception ex)
            {
                Log.SetAppenderError(ex);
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

                // 日志满时，备份并清空
                if (info.Counter > MaximumSize)
                {
                    SqliteLogPersistence.BackupAndClear(eaLogProperties.GetDirectoryFullPath(), lastRunningNumber, MaxSizeRollBackups);
                }

                // 保存请求日志
                if (requests.Count > 0)
                {
                    RequestSendBuffer(requests);
                }

                // 保存性能日志
                if (performances.Count > 0)
                {
                    PerformanceSendBuffer(performances);
                }

                // 保存SQL
                if (sqls.Count > 0)
                {
                    SqlSendBuffer(sqls);
                }

                // 保存审核日志
                if (audits.Count > 0)
                {
                    AuditSendBuffer(audits);
                }

                stopwatch.Stop();
                logCount += events.Length;
                totalTicks += stopwatch.ElapsedTicks;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="level"></param>
        private static void SetInfo(LogLevelInfo info, Level level)
        {
            if (level.Value == Level.Fatal.Value)
            {
                info.AddFatal();
            }
            else if (level.Value == Level.Error.Value)
            {
                info.AddError();
            }
            else
            {
                info.Add();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="properties"></param>
        /// <param name="name"></param>
        /// <param name="default"></param>
        /// <returns></returns>
        private static T GetProperty<T>(PropertiesDictionary properties, string name, T @default)
        {
            if (properties.Contains(name))
            {
                try
                {
                    return (T)properties[name];
                }
                catch
                {
                    return @default;
                }
            }
            else
            {
                return @default;
            }
        }

        #region 请求日志

        /// <summary>
        /// 准备请求日志的数据连接和数据命令
        /// </summary>
        /// <param name="eaLogProperties"></param>
        /// <param name="connection"></param>
        /// <param name="command"></param>
        /// <param name="detailCommand"></param>
        private static void RequestPrepare(LogProperties eaLogProperties, out IDbConnection connection, out IDbCommand command, out IDbCommand detailCommand)
        {
            string connectionString = SqliteRequestPersistence.BuildConnectionString(eaLogProperties.GetDirectoryFullPath());
            connection = SqlitePersistence.CreateConnection();
            connection.ConnectionString = connectionString;
            connection.Open();

            command = connection.CreateCommand();
            command.CommandText = SqliteRequestPersistence.SQL_INSERT;
            command.CommandType = CommandType.Text;
            SqliteRequestPersistence.PrepareCommand(command);
            command.Prepare();

            detailCommand = connection.CreateCommand();
            detailCommand.CommandText = SqliteRequestPersistence.SQL_DETAIL_INSERT;
            detailCommand.CommandType = CommandType.Text;
            SqliteRequestPersistence.PrepareDetailCommand(detailCommand);
            detailCommand.Prepare();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="events"></param>
        private void RequestSendBuffer(List<LoggingEvent> events)
        {
            LogProperties eaLogProperties = EaConfigurationSection.GetCurrent().Log;
            RequestInfo info = null;
            long lastRunningNumber = 0L;

            IDbConnection connection;
            IDbCommand command, detailCommand ;
            RequestPrepare(eaLogProperties, out connection, out command, out detailCommand);

            try
            {
                info = SqliteRequestPersistence.GetInfo(connection);
                using (IDbTransaction transaction = connection.BeginTransaction())
                {
                    foreach (LoggingEvent loggingEvent in events)
                    {
                        LoggingEventData data = loggingEvent.GetLoggingEventData();
                        log4net.Util.PropertiesDictionary properties = data.Properties;
                        lastRunningNumber = LogContext.NextRunningNumber();

                        info.Add();

                        Comb id = Comb.NewComb();
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_ID, id);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_RUNNING_NUMBER, lastRunningNumber);
                        // 用请求开始时间来取代日志记录时间
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_DATE, ((DateTime)properties[RequestPersistence.FIELD_START]).Ticks);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_THREAD, data.ThreadName);
                        AbstractSqliteLogPersistence.SetValue(command, RequestPersistence.FIELD_METHOD, properties[RequestPersistence.FIELD_METHOD]);
                        AbstractSqliteLogPersistence.SetValue(command, RequestPersistence.FIELD_PATH, properties[RequestPersistence.FIELD_PATH]);
                        AbstractSqliteLogPersistence.SetValue(command, RequestPersistence.FIELD_USER_AGENT, properties[RequestPersistence.FIELD_USER_AGENT]);

                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_PROCESS_ID, properties[CommonPersistence.FIELD_PROCESS_ID], 0L);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_KERNEL_ID, properties[CommonPersistence.FIELD_KERNEL_ID], 0L);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_TRACE_ID, properties[CommonPersistence.PROPERTY_TRACE_ID], Comb.Empty);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_SPAN_ID, properties[CommonPersistence.PROPERTY_SPAN_ID], 0L);
                        AbstractSqliteLogPersistence.SetValue(command, RequestPersistence.FIELD_IP_ADDRESS, properties[RequestPersistence.FIELD_IP_ADDRESS], String.Empty);
                        AbstractSqliteLogPersistence.SetValue(command, RequestPersistence.FIELD_HTTP_STATUS_CODE, properties[RequestPersistence.FIELD_HTTP_STATUS_CODE], 0);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_IDENTITY_ID, properties[CommonPersistence.FIELD_IDENTITY_ID], Comb.Empty);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_USER_KEY, properties[CommonPersistence.FIELD_USER_KEY], String.Empty);
                        AbstractSqliteLogPersistence.SetValue(command, RequestPersistence.FIELD_RESPONDER_MOLD_ID, properties[RequestPersistence.FIELD_RESPONDER_MOLD_ID], Comb.Empty);
                        AbstractSqliteLogPersistence.SetValue(command, RequestPersistence.FIELD_RESPONDER_ID, properties[RequestPersistence.FIELD_RESPONDER_ID], Comb.Empty);

                        AbstractSqliteLogPersistence.SetValue(command, RequestPersistence.FIELD_TIME_SPAN, properties[RequestPersistence.FIELD_TIME_SPAN], 0L);

                        command.ExecuteNonQuery();

                        // 保存详情
                        AbstractSqliteLogPersistence.SetValue(detailCommand, CommonPersistence.FIELD_ID, id);
                        AbstractSqliteLogPersistence.SetValue(detailCommand, RequestPersistence.FIELD_REQUEST, properties[RequestPersistence.FIELD_REQUEST]);
                        AbstractSqliteLogPersistence.SetValue(detailCommand, RequestPersistence.FIELD_RESPONSE, properties[RequestPersistence.FIELD_RESPONSE]);
                        detailCommand.ExecuteNonQuery();
                    }

                    SqliteRequestPersistence.SaveInfo(connection, info);
                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                Log.SetAppenderError(ex);
            }
            finally
            {
                if (command != null)
                {
                    command.Dispose();
                }
                if (detailCommand != null)
                {
                    detailCommand.Dispose();
                }
                if (connection != null)
                {
                    connection.Close();
                }

                // 日志满时，备份并清空
                if (info.Counter > MaximumSize)
                {
                    SqliteRequestPersistence.BackupAndClear(eaLogProperties.GetDirectoryFullPath(), lastRunningNumber, MaxSizeRollBackups);
                }
            }
        }

        #endregion

        #region 性能日志

        /// <summary>
        /// 准备性能日志的数据连接和数据命令
        /// </summary>
        /// <param name="eaLogProperties"></param>
        /// <param name="connection"></param>
        /// <param name="command"></param>
        private static void PerformancePrepare(LogProperties eaLogProperties, out IDbConnection connection, out IDbCommand command)
        {
            string connectionString = SqlitePerformancePersistence.BuildConnectionString(eaLogProperties.GetDirectoryFullPath());
            connection = SqlitePersistence.CreateConnection();
            connection.ConnectionString = connectionString;
            connection.Open();

            command = connection.CreateCommand();
            command.CommandText = SqlitePerformancePersistence.SQL_INSERT;
            command.CommandType = CommandType.Text;
            SqlitePerformancePersistence.PrepareCommand(command);
            command.Prepare();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="events"></param>
        private void PerformanceSendBuffer(List<LoggingEvent> events)
        {
            LogProperties eaLogProperties = EaConfigurationSection.GetCurrent().Log;
            RequestInfo info = null;
            long lastRunningNumber = 0L;

            IDbConnection connection;
            IDbCommand command;
            PerformancePrepare(eaLogProperties, out connection, out command);

            try
            {
                info = SqlitePerformancePersistence.GetInfo(connection);
                using (IDbTransaction transaction = connection.BeginTransaction())
                {
                    foreach (LoggingEvent loggingEvent in events)
                    {
                        LoggingEventData data = loggingEvent.GetLoggingEventData();
                        log4net.Util.PropertiesDictionary properties = data.Properties;
                        IReadOnlyList<PerformanceSpan> spans = properties[PerformancePersistence.FIELD_SPANS] as IReadOnlyList<PerformanceSpan>;
                        if (spans == null || spans.Count == 0)
                        {
                            continue;
                        }

                        foreach (PerformanceSpan span in spans)
                        {
                            lastRunningNumber = LogContext.NextRunningNumber();
                            info.Add();

                            AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_ID, Comb.NewComb());
                            AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_RUNNING_NUMBER, lastRunningNumber);
                            AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_DATE, span.StartTicks);
                            string threadName = !String.IsNullOrEmpty(span.ThreadName) ? span.ThreadName : data.ThreadName;
                            AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_THREAD,
                                Truncate(threadName, CommonPersistence.FIELD_THREAD_LENGTH));
                            AbstractSqliteLogPersistence.SetValue(command, PerformancePersistence.FIELD_COMMENT,
                                Truncate(span.Comment, PerformancePersistence.FIELD_COMMENT_LENGTH));

                            AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_PROCESS_ID, properties[CommonPersistence.FIELD_PROCESS_ID], 0L);
                            AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_KERNEL_ID, properties[CommonPersistence.FIELD_KERNEL_ID], 0L);
                            AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_TRACE_ID, span.TraceId);
                            AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_SPAN_ID, span.SpanId);
                            AbstractSqliteLogPersistence.SetValue(command, PerformancePersistence.FIELD_PARENT_SPAN_ID, span.ParentSpanId);
                            AbstractSqliteLogPersistence.SetValue(command, PerformancePersistence.FIELD_LEVEL, span.Level);
                            AbstractSqliteLogPersistence.SetValue(command, PerformancePersistence.FIELD_TAGS,
                                Truncate(span.Tags == null || span.Tags.Length == 0 ? String.Empty : CUtil.Join(span.Tags, Formatter.COMMA),
                                    PerformancePersistence.FIELD_TAGS_LENGTH));
                            AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_IDENTITY_ID, properties[CommonPersistence.FIELD_IDENTITY_ID], Comb.Empty);
                            AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_USER_KEY, properties[CommonPersistence.FIELD_USER_KEY], String.Empty);
                            AbstractSqliteLogPersistence.SetValue(command, PerformancePersistence.FIELD_TIME_SPAN, span.DurationTicks);

                            command.ExecuteNonQuery();
                        }
                    }

                    SqlitePerformancePersistence.SaveInfo(connection, info);
                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                Log.SetAppenderError(ex);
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

                // 日志满时，备份并清空
                if (info.Counter > MaximumSize)
                {
                    SqlitePerformancePersistence.BackupAndClear(eaLogProperties.GetDirectoryFullPath(), lastRunningNumber, MaxSizeRollBackups);
                }
            }
        }

        /// <summary>
        /// 截断字符串（数据库列有长度上限）
        /// </summary>
        /// <param name="value"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        private static string Truncate(string value, int length)
        {
            if (String.IsNullOrEmpty(value))
            {
                return String.Empty;
            }
            return value.Length <= length ? value : value.Substring(0, length);
        }

        #endregion

        #region SQL日志

        /// <summary>
        /// 准备SQL日志的数据连接和数据命令
        /// </summary>
        /// <param name="eaLogProperties"></param>
        /// <param name="connection"></param>
        /// <param name="command"></param>
        private static void SqlPrepare(LogProperties eaLogProperties, out IDbConnection connection, out IDbCommand command)
        {
            string connectionString = SqliteSqlPersistence.BuildConnectionString(eaLogProperties.GetDirectoryFullPath());
            connection = SqlitePersistence.CreateConnection();
            connection.ConnectionString = connectionString;
            connection.Open();

            command = connection.CreateCommand();
            command.CommandText = SqliteSqlPersistence.SQL_INSERT;
            command.CommandType = CommandType.Text;
            SqliteSqlPersistence.PrepareCommand(command);
            command.Prepare();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="events"></param>
        private void SqlSendBuffer(List<LoggingEvent> events)
        {
            LogProperties eaLogProperties = EaConfigurationSection.GetCurrent().Log;
            RequestInfo info = null;
            long lastRunningNumber = 0L;

            IDbConnection connection;
            IDbCommand command;
            SqlPrepare(eaLogProperties, out connection, out command);

            try
            {
                info = SqliteSqlPersistence.GetInfo(connection);
                using (IDbTransaction transaction = connection.BeginTransaction())
                {
                    foreach (LoggingEvent loggingEvent in events)
                    {
                        LoggingEventData data = loggingEvent.GetLoggingEventData();
                        log4net.Util.PropertiesDictionary properties = data.Properties;
                        lastRunningNumber = LogContext.NextRunningNumber();

                        info.Add();

                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_ID, Comb.NewComb());
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_RUNNING_NUMBER, lastRunningNumber);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_DATE, data.TimeStampUtc.ToLocalTime().Ticks);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_THREAD, data.ThreadName);
                        AbstractSqliteLogPersistence.SetValue(command, SqlPersistence.FIELD_COMMENT, properties[SqlPersistence.FIELD_COMMENT]);
                        AbstractSqliteLogPersistence.SetValue(command, SqlPersistence.FIELD_SQL, properties[SqlPersistence.FIELD_SQL]);

                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_PROCESS_ID, properties[CommonPersistence.FIELD_PROCESS_ID], 0L);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_KERNEL_ID, properties[CommonPersistence.FIELD_KERNEL_ID], 0L);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_TRACE_ID, properties[CommonPersistence.PROPERTY_TRACE_ID], Comb.Empty);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_SPAN_ID, properties[CommonPersistence.PROPERTY_SPAN_ID], 0L);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_IDENTITY_ID, properties[CommonPersistence.FIELD_IDENTITY_ID], Comb.Empty);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_USER_KEY, properties[CommonPersistence.FIELD_USER_KEY], String.Empty);

                        AbstractSqliteLogPersistence.SetValue(command, SqlPersistence.FIELD_TIME_SPAN, properties[SqlPersistence.FIELD_TIME_SPAN], 0L);

                        command.ExecuteNonQuery();
                    }

                    SqliteSqlPersistence.SaveInfo(connection, info);
                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                Log.SetAppenderError(ex);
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

                // 日志满时，备份并清空
                if (info.Counter > MaximumSize)
                {
                    SqliteSqlPersistence.BackupAndClear(eaLogProperties.GetDirectoryFullPath(), lastRunningNumber, MaxSizeRollBackups);
                }
            }
        }

        #endregion

        #region 审核日志

        /// <summary>
        /// 准备审核日志的数据连接和数据命令
        /// </summary>
        /// <param name="eaLogProperties"></param>
        /// <param name="connection"></param>
        /// <param name="command"></param>
        private static void AuditPrepare(LogProperties eaLogProperties, out IDbConnection connection, out IDbCommand command)
        {
            string connectionString = SqliteAuditPersistence.BuildConnectionString(eaLogProperties.GetDirectoryFullPath());
            connection = SqlitePersistence.CreateConnection();
            connection.ConnectionString = connectionString;
            connection.Open();

            command = connection.CreateCommand();
            command.CommandText = SqliteAuditPersistence.SQL_INSERT;
            command.CommandType = CommandType.Text;
            SqliteAuditPersistence.PrepareCommand(command);
            command.Prepare();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="events"></param>
        private void AuditSendBuffer(List<LoggingEvent> events)
        {
            LogProperties eaLogProperties = EaConfigurationSection.GetCurrent().Log;
            RequestInfo info = null;
            long lastRunningNumber = 0L;

            IDbConnection connection;
            IDbCommand command;
            AuditPrepare(eaLogProperties, out connection, out command);

            try
            {
                info = SqliteAuditPersistence.GetInfo(connection);
                using (IDbTransaction transaction = connection.BeginTransaction())
                {
                    foreach (LoggingEvent loggingEvent in events)
                    {
                        LoggingEventData data = loggingEvent.GetLoggingEventData();
                        log4net.Util.PropertiesDictionary properties = data.Properties;
                        lastRunningNumber = LogContext.NextRunningNumber();

                        info.Add();

                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_ID, Comb.NewComb());
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_RUNNING_NUMBER, lastRunningNumber);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_DATE, data.TimeStampUtc.Ticks);
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_THREAD, data.ThreadName);
                        int entity = GetProperty(properties, AuditPersistence.FIELD_ENTITY, 0);
                        int dataStatus = GetProperty(properties, AuditPersistence.FIELD_DATA_STATUS, -1);
                        int action = GetProperty(properties, AuditPersistence.FIELD_ACTION, (int)AuditAction.Other);
                        int quantity = GetProperty(properties, AuditPersistence.FIELD_QUANTITY, 1);
                        int category = GetProperty(properties, AuditPersistence.FIELD_CATEGORY, (int)AuditCategory.Other);
                        int result = GetProperty(properties, AuditPersistence.FIELD_RESULT, (int)AuditResult.Unknown);
                        int client = GetProperty(properties, AuditPersistence.FIELD_CLIENT, (int)AuditClient.Other);
                        string clientKey = GetProperty(properties, AuditPersistence.FIELD_CLIENT_KEY, String.Empty);
                        string targetType = GetProperty(properties, AuditPersistence.FIELD_TARGET_TYPE, String.Empty);
                        string targetId = GetProperty(properties, AuditPersistence.FIELD_TARGET_ID, String.Empty);
                        long duration = GetProperty(properties, AuditPersistence.FIELD_DURATION, 0L);
                        if (!properties.Contains(AuditPersistence.FIELD_ACTION)
                            || !properties.Contains(AuditPersistence.FIELD_QUANTITY)
                            || entity == 0
                            || (action == 0 && dataStatus != 1))
                        {
                            AuditDiagnose.Write("SqliteAppender.AuditSendBuffer",
                                $"HasEntity={properties.Contains(AuditPersistence.FIELD_ENTITY)}; Entity={entity}; HasDataStatus={properties.Contains(AuditPersistence.FIELD_DATA_STATUS)}; DataStatus={dataStatus}; HasAction={properties.Contains(AuditPersistence.FIELD_ACTION)}; Action={action}; HasQuantity={properties.Contains(AuditPersistence.FIELD_QUANTITY)}; Quantity={quantity}; RawEntity={FormatValue(properties[AuditPersistence.FIELD_ENTITY])}; RawDataStatus={FormatValue(properties[AuditPersistence.FIELD_DATA_STATUS])}; RawAction={FormatValue(properties[AuditPersistence.FIELD_ACTION])}; RawQuantity={FormatValue(properties[AuditPersistence.FIELD_QUANTITY])}; Mvid={typeof(Log4NetLogger).Assembly.ManifestModule.ModuleVersionId}; TraceId={GetProperty(properties, CommonPersistence.PROPERTY_TRACE_ID, Comb.Empty)}");
                        }

                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_ENTITY, entity);
                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_DATA_ID, GetProperty(properties, AuditPersistence.FIELD_DATA_ID, Comb.Empty));
                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_DATA_STATUS, dataStatus);
                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_ACTION, action);
                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_QUANTITY, quantity);
                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_CATEGORY, category);
                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_RESULT, result);
                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_CLIENT, client);
                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_CLIENT_KEY, clientKey ?? String.Empty);
                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_TARGET_TYPE, targetType ?? String.Empty);
                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_TARGET_ID, targetId ?? String.Empty);
                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_DURATION, duration);
                        AbstractSqliteLogPersistence.SetValue(command, AuditPersistence.FIELD_DETAIL, GetProperty(properties, AuditPersistence.FIELD_DETAIL, String.Empty));

                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_PROCESS_ID, GetProperty(properties, CommonPersistence.FIELD_PROCESS_ID, 0L));
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_KERNEL_ID, GetProperty(properties, CommonPersistence.FIELD_KERNEL_ID, 0L));
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_TRACE_ID, GetProperty(properties, CommonPersistence.PROPERTY_TRACE_ID, Comb.Empty));
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_SPAN_ID, GetProperty(properties, CommonPersistence.PROPERTY_SPAN_ID, 0L));
                        AbstractSqliteLogPersistence.SetValue(command, RequestPersistence.FIELD_IP_ADDRESS, GetProperty(properties, LogPersistence.FIELD_IP_ADDRESS, String.Empty));
                        AbstractSqliteLogPersistence.SetValue(command, RequestPersistence.FIELD_HTTP_STATUS_CODE, GetProperty(properties, LogPersistence.FIELD_HTTP_STATUS_CODE, 0));
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_IDENTITY_ID, GetProperty(properties, CommonPersistence.FIELD_IDENTITY_ID, Comb.Empty));
                        AbstractSqliteLogPersistence.SetValue(command, CommonPersistence.FIELD_USER_KEY, GetProperty(properties, CommonPersistence.FIELD_USER_KEY, String.Empty));

                        command.ExecuteNonQuery();
                    }

                    SqliteAuditPersistence.SaveInfo(connection, info);
                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                Log.SetAppenderError(ex);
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

                // 审核日志满时，备份并清空（按审核日志独立的容量/备份策略留存）
                if (info.Counter > AuditMaximumSize)
                {
                    SqliteAuditPersistence.BackupAndClear(eaLogProperties.GetDirectoryFullPath(), lastRunningNumber, AuditMaxSizeRollBackups);
                }
            }
        }

        #endregion

        /// <summary>
        /// 诊断用：格式化属性原始值
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static string FormatValue(object value)
        {
            return value == null ? "null" : $"{value}({value.GetType().Name})";
        }

        #region 诊断信息

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendFormat("Lossy = {0}, LossyEvaluator = {1}, BufferSize= {2}, Evaluator = {3}, Fix = {4}",
                Lossy, LossyEvaluator, BufferSize, Evaluator, Fix)
                .AppendLine();

            builder.AppendFormat("FilterEvent {0} times, PreAppendCheck {1} times, Append {2} times, BatchAppend {3} times, SendFromBuffer {4} times, SendBuffer {5} times", 
                invokeFilterEventCount, invokePreAppendCheckCount, invokeAppendCount, invokeBatchAppendCount, invokeSendFromBufferCount, invokeSendBufferCount)
                .AppendLine();

            TimeSpan timeSpan = new TimeSpan(totalTicks);
            builder.AppendFormat("Writing {0} logs, consuming {1}, average {2} logs per second.", logCount, Formatter.TimeSpanLocal(timeSpan, TimeUnit.Second, 2), logCount / timeSpan.TotalSeconds)
                .AppendLine();

            builder.AppendLine("---------------").AppendLine("   Exceptions").AppendLine("---------------")
                .AppendLine(CUtil.Join(exceptions, Environment.NewLine));

            return builder.ToString();
        }

        #endregion
    }
}
