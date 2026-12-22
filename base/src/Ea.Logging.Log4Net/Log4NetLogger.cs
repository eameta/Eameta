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
using System.Diagnostics;
using System.Reflection;
using Ea.Authorization;
using Ea.Data;
using log4net;
using log4net.Core;

namespace Ea.Logging.Log4Net
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Log4NetLogger : ILogger
    {
        private static readonly Type DeclaringType = MethodBase.GetCurrentMethod().DeclaringType;

        private readonly log4net.Core.ILogger logger;

        /// <summary>
        /// 
        /// </summary>
        public Log4NetLogger()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="log"></param>
        internal Log4NetLogger(ILog log)
            : this(log.Logger)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logger"></param>
        internal Log4NetLogger(log4net.Core.ILogger logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="level"></param>
        /// <param name="message"></param>
        /// <param name="stackTrace"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private LoggingEvent BuildEvent(Level level, string message, StackTrace stackTrace, IMetaModel model)
        {
            LoggingEvent loggingEvent = new LoggingEvent(DeclaringType, logger.Repository, logger.Name, level, message, null);
            SetProperties(loggingEvent, null, stackTrace, null);
            return loggingEvent;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="level"></param>
        /// <param name="stackTrace"></param>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        private LoggingEvent BuildEvent(Level level, StackTrace stackTrace, IMetaModel model, string format, params object[] args)
        {
            LoggingEvent loggingEvent = new LoggingEvent(DeclaringType, logger.Repository, logger.Name, level, String.Format(format, args), null);
            SetProperties(loggingEvent, null, stackTrace, model);
            return loggingEvent;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="level"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private LoggingEvent BuildEvent(Level level, string message, Exception exception, StackTrace stackTrace, IMetaModel model)
        {
            LoggingEvent loggingEvent = new LoggingEvent(DeclaringType, logger.Repository, logger.Name, level, message, exception);
            SetProperties(loggingEvent, exception, stackTrace, model);
            return loggingEvent;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loggingEvent"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        /// <param name="model"></param>
        private static void SetProperties(LoggingEvent loggingEvent, Exception exception, StackTrace stackTrace, IMetaModel model)
        {
            Principal principal = Principal.Current;
            if (principal != null)
            {
                loggingEvent.Properties[CommonPersistence.FIELD_IDENTITY_ID] = principal.Identity.Id;
            }

            if (stackTrace != null)
            {
                loggingEvent.Properties[LogPersistence.FIELD_MESSAGE2] = stackTrace.ToString();
            }

            LogContext logContext = LogContext.Current;
            loggingEvent.Properties[CommonPersistence.FIELD_USER_KEY] = principal != null && principal.Identity != null && !principal.Identity.UserKey.IsEmpty
                ? principal.Identity.UserKey.ToString()
                : (logContext.UserKey ?? String.Empty);
            loggingEvent.Properties[LogContext.PROPERTY_IS_IGNORE_DEBUG] = logContext.IsDebugIgnore;
            loggingEvent.Properties[CommonPersistence.FIELD_PROCESS_ID] = Kernel.ProcessId;
            loggingEvent.Properties[CommonPersistence.FIELD_KERNEL_ID] = logContext.KernelId;
            loggingEvent.Properties[LogPersistence.FIELD_THREAD_RUN_ID] = logContext.ThreadRunId;
            loggingEvent.Properties[CommonPersistence.PROPERTY_TRACE_ID] = logContext.TraceId;
            loggingEvent.Properties[CommonPersistence.PROPERTY_SPAN_ID] = logContext.SpanId;
            loggingEvent.Properties[LogPersistence.FIELD_IP_ADDRESS] = logContext.IpAddress?.ToString();
            loggingEvent.Properties[LogPersistence.FIELD_HTTP_STATUS_CODE] = logContext.HttpStatusCode;
            loggingEvent.Properties[LogPersistence.FIELD_RESPONDER_MOLD_ID] = logContext.ResponderMoldId;
            loggingEvent.Properties[LogPersistence.FIELD_RESPONDER_ID] = logContext.ResponderId;

            loggingEvent.Properties[LogPersistence.FIELD_META_STORE_TYPE] = (int)logContext.MetaItemStoreType;
            loggingEvent.Properties[LogPersistence.FIELD_META_ITEM_PATH] = logContext.MetaItemPath;

            if (model != null)
            {
                // 优先采用直接传入的元模型
                loggingEvent.Properties[LogPersistence.FIELD_META_MODEL_SOURCE] = (int)MetaUtil.GetPrimary(model).MetaModelSource;
                loggingEvent.Properties[LogPersistence.FIELD_META_MODEL_KEY] = MetaUtil.BuildKey(model);
            }
            else if (exception != null)
            {
                MetaModelException metaModelException = exception as MetaModelException;
                if (metaModelException != null)
                {
                    loggingEvent.Properties[LogPersistence.FIELD_META_MODEL_SOURCE] = (int)metaModelException.MetaModelSource;
                    loggingEvent.Properties[LogPersistence.FIELD_META_MODEL_KEY] = metaModelException.MetaModelKey;
                }
            }

            if (logContext.MetaModelKey != null)
            {
                loggingEvent.Properties[LogPersistence.FIELD_META_MODEL_SOURCE] = logContext.MetaModelSource;
                loggingEvent.Properties[LogPersistence.FIELD_META_MODEL_KEY] = logContext.MetaModelKey;
            }
        }

        #region Debug

        /// <summary>
        /// 
        /// </summary>
        public bool IsDebugEnabled
        {
            get { return logger.IsEnabledFor(Level.Debug) && !Context.IsDebugIgnore; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void DebugFormat(string format, params object[] args)
        {
            if (IsDebugEnabled)
            {
                logger.Log(BuildEvent(Level.Debug, null, null, format, args));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Debug(string message, Exception exception)
        {
            if (IsDebugEnabled)
            {
                logger.Log(BuildEvent(Level.Debug, message, exception, null, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public void Debug(string message)
        {
            if (IsDebugEnabled)
            {
                logger.Log(BuildEvent(Level.Debug, message, null, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void DebugFormat(IMetaModel model, string format, params object[] args)
        {
            if (IsDebugEnabled)
            {
                logger.Log(BuildEvent(Level.Debug, null, model, format, args));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Debug(IMetaModel model, string message, Exception exception)
        {
            if (IsDebugEnabled)
            {
                logger.Log(BuildEvent(Level.Debug, message, exception, null, model));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Debug(IMetaModel model, string message)
        {
            if (IsDebugEnabled)
            {
                logger.Log(BuildEvent(Level.Debug, message, null, model));
            }
        }

        #endregion

        #region Info

        /// <summary>
        /// 
        /// </summary>
        public bool IsInfoEnabled
        {
            get { return logger.IsEnabledFor(Level.Info) && !Context.IsInfoIgnore; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void InfoFormat(string format, params object[] args)
        {
            if (IsInfoEnabled)
            {
                logger.Log(BuildEvent(Level.Info, null, null, format, args));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Info(string message, Exception exception)
        {
            if (IsInfoEnabled)
            {
                logger.Log(BuildEvent(Level.Info, message, exception, null, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public void Info(string message)
        {
            if (IsInfoEnabled)
            {
                logger.Log(BuildEvent(Level.Info, message, null, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void InfoFormat(IMetaModel model, string format, params object[] args)
        {
            if (IsInfoEnabled)
            {
                logger.Log(BuildEvent(Level.Info, null, model, format, args));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Info(IMetaModel model, string message, Exception exception)
        {
            if (IsInfoEnabled)
            {
                logger.Log(BuildEvent(Level.Info, message, exception, null, model));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Info(IMetaModel model, string message)
        {
            if (IsInfoEnabled)
            {
                logger.Log(BuildEvent(Level.Info, message, null, model));
            }
        }

        #endregion

        #region Warn

        /// <summary>
        /// 
        /// </summary>
        public bool IsWarnEnabled
        {
            get { return logger.IsEnabledFor(Level.Warn); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void WarnFormat(string format, params object[] args)
        {
            if (IsWarnEnabled)
            {
                logger.Log(BuildEvent(Level.Warn, null, null, format, args));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Warn(string message, Exception exception)
        {
            if (IsWarnEnabled)
            {
                logger.Log(BuildEvent(Level.Warn, message, exception, null, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public void Warn(string message)
        {
            if (IsWarnEnabled)
            {
                logger.Log(BuildEvent(Level.Warn, message, null, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void WarnFormat(IMetaModel model, string format, params object[] args)
        {
            if (IsWarnEnabled)
            {
                logger.Log(BuildEvent(Level.Warn, null, model, format, args));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Warn(IMetaModel model, string message, Exception exception)
        {
            if (IsWarnEnabled)
            {
                logger.Log(BuildEvent(Level.Warn, message, exception, null, model));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Warn(IMetaModel model, string message)
        {
            if (IsWarnEnabled)
            {
                logger.Log(BuildEvent(Level.Warn, message, null, model));
            }
        }

        #endregion

        #region Error

        /// <summary>
        /// 
        /// </summary>
        public bool IsErrorEnabled
        {
            get { return logger.IsEnabledFor(Level.Error); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void ErrorFormat(string format, params object[] args)
        {
            if (IsErrorEnabled)
            {
                logger.Log(BuildEvent(Level.Error, null, null, format, args));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="exception"></param>
        public void Error(Exception exception)
        {
            if (IsErrorEnabled)
            {
                logger.Log(BuildEvent(Level.Error, exception == null ? null : exception.Message, exception, null, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Error(string message, Exception exception)
        {
            if (IsErrorEnabled)
            {
                logger.Log(BuildEvent(Level.Error, message, exception, null, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        public void Error(string message, Exception exception, StackTrace stackTrace)
        {
            if (IsErrorEnabled)
            {
                logger.Log(BuildEvent(Level.Error, message, exception, stackTrace, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public void Error(string message)
        {
            if (IsErrorEnabled)
            {
                logger.Log(BuildEvent(Level.Error, message, null, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void ErrorFormat(IMetaModel model, string format, params object[] args)
        {
            if (IsErrorEnabled)
            {
                logger.Log(BuildEvent(Level.Error, null, model, format, args));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="exception"></param>
        public void Error(IMetaModel model, Exception exception)
        {
            if (IsErrorEnabled)
            {
                logger.Log(BuildEvent(Level.Error, exception == null ? null : exception.Message, exception, null, model));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Error(IMetaModel model, string message, Exception exception)
        {
            if (IsErrorEnabled)
            {
                logger.Log(BuildEvent(Level.Error, message, exception, null, model));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        public void Error(IMetaModel model, string message, Exception exception, StackTrace stackTrace)
        {
            if (IsErrorEnabled)
            {
                logger.Log(BuildEvent(Level.Error, message, exception, stackTrace, model));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Error(IMetaModel model, string message)
        {
            if (IsErrorEnabled)
            {
                logger.Log(BuildEvent(Level.Error, message, null, model));
            }
        }

        #endregion

        #region Fatal

        /// <summary>
        /// 
        /// </summary>
        public bool IsFatalEnabled
        {
            get { return logger.IsEnabledFor(Level.Fatal); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void FatalFormat(string format, params object[] args)
        {
            if (IsFatalEnabled)
            {
                logger.Log(BuildEvent(Level.Fatal, null, null, format, args));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Fatal(string message, Exception exception)
        {
            if (IsFatalEnabled)
            {
                logger.Log(BuildEvent(Level.Fatal, message, exception, null, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        public void Fatal(string message, Exception exception, StackTrace stackTrace)
        {
            if (IsFatalEnabled)
            {
                logger.Log(BuildEvent(Level.Fatal, message, exception, stackTrace, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public void Fatal(string message)
        {
            if (IsFatalEnabled)
            {
                logger.Log(BuildEvent(Level.Fatal, message, null, null));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void FatalFormat(IMetaModel model, string format, params object[] args)
        {
            if (IsFatalEnabled)
            {
                logger.Log(BuildEvent(Level.Fatal, null, model, format, args));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Fatal(IMetaModel model, string message, Exception exception)
        {
            if (IsFatalEnabled)
            {
                logger.Log(BuildEvent(Level.Fatal, message, exception, null, model));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        public void Fatal(IMetaModel model, string message, Exception exception, StackTrace stackTrace)
        {
            if (IsFatalEnabled)
            {
                logger.Log(BuildEvent(Level.Fatal, message, exception, stackTrace, model));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Fatal(IMetaModel model, string message)
        {
            if (IsFatalEnabled)
            {
                logger.Log(BuildEvent(Level.Fatal, message, null, model));
            }
        }

        #endregion

        #region 性能相关

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        public void Timeconsuming(string comment)
        {
            LogProperties logProperties = EaConfigurationSection.GetCurrent().Log;
            IReadOnlyList<PerformanceSpan> spans = PerformanceTracer.Filter(Context.Timeconsuming.Take(),
                logProperties.PerformanceMinDurationMs, logProperties.PerformanceMaxSpansPerTrace);
            if (spans.Count == 0)
            {
                return;
            }

            LoggingEvent loggingEvent = BuildEvent(Level.Info, (string)null, null, null);
            loggingEvent.Properties[PerformancePersistence.FIELD_COMMENT] = comment ?? String.Empty;
            loggingEvent.Properties[PerformancePersistence.FIELD_SPANS] = spans;
            loggingEvent.Properties[LogPersistence.FIELD_TIME_SPAN] = Context.Timeconsuming.GetTimeSpan().Ticks;
            logger.Log(loggingEvent);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="tags"></param>
        public void Start(string comment, params string[] tags)
        {
            Context.Timeconsuming.Start(comment, tags);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long Stop()
        {
            return Context.Timeconsuming.Stop();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="tags"></param>
        public void StartStop(string comment, params string[] tags)
        {
            Context.Timeconsuming.Start(comment, tags);
            Context.Timeconsuming.Stop();
        }

        #endregion

        #region 跟踪

        /// <summary>
        /// 
        /// </summary>
        /// <param name="brief"></param>
        public void TraceStart(string brief)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public void TraceEnd()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        public void TraceRequest(string request)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="response"></param>
        public void TraceResponse(string response)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="method"></param>
        /// <param name="userAgent"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        public void Request(string path, string method, string userAgent, string request, string response)
        {
            LoggingEvent loggingEvent = BuildEvent(Level.Info, (string)null, null, null);

            loggingEvent.Properties[RequestPersistence.FIELD_START] = Context.TraceStart;
            loggingEvent.Properties[RequestPersistence.FIELD_METHOD] = method ?? String.Empty;
            loggingEvent.Properties[RequestPersistence.FIELD_PATH] = path ?? String.Empty;
            loggingEvent.Properties[RequestPersistence.FIELD_USER_AGENT] = userAgent ?? String.Empty;
            loggingEvent.Properties[RequestPersistence.FIELD_REQUEST] = request ?? String.Empty;
            loggingEvent.Properties[RequestPersistence.FIELD_RESPONSE] = response ?? String.Empty;
            long timeSpan = Context.Timeconsuming.GetTimeSpan().Ticks;
            loggingEvent.Properties[RequestPersistence.FIELD_TIME_SPAN] = timeSpan;

            logger.Log(loggingEvent);
        }

        #endregion

        #region Sql

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="timeconsuming"></param>
        public void Sql(string sql, long timeconsuming)
        {
            LoggingEvent loggingEvent = BuildEvent(Level.Info, (string)null, null, null);
            loggingEvent.Properties[SqlPersistence.FIELD_COMMENT] = sql ?? String.Empty;
            loggingEvent.Properties[SqlPersistence.FIELD_SQL] = sql;
            loggingEvent.Properties[LogPersistence.FIELD_TIME_SPAN] = timeconsuming;
            logger.Log(loggingEvent);
        }

        #endregion

        #region 审核日志

        /// <summary>
        /// 记录审核日志
        /// </summary>
        /// <param name="entry"></param>
        public void Audit(AuditEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            // 导入等作用域内：把逐条新增归入作用域的操作类型，并附带作用域说明
            AuditScope scope = AuditScope.Current;
            if (scope != null && entry.Action == AuditAction.Create && scope.Action != AuditAction.Create)
            {
                entry.Action = scope.Action;
                entry.Quantity = 1;
                if (!String.IsNullOrEmpty(scope.Detail))
                {
                    entry.Detail = String.IsNullOrEmpty(entry.Detail) ? scope.Detail : entry.Detail + " | " + scope.Detail;
                }
            }

            if (entry.EntitySn == 0 || entry.Quantity <= 0 || (entry.Action == AuditAction.Create && entry.DataStatus != DataStatus.New))
            {
                AuditDiagnose.Write("Log4NetLogger.Audit",
                    $"Category={entry.Category}; Action={entry.Action}({(int)entry.Action}); Result={entry.Result}; Client={entry.Client}; EntitySn={entry.EntitySn}; DataId={entry.DataId}; DataStatus={(entry.DataStatus.HasValue ? entry.DataStatus.Value.ToString() : "null")}; Quantity={entry.Quantity}; Scope={(scope == null ? "null" : scope.Action + ":" + scope.Detail)}; Log4NetMvid={typeof(Log4NetLogger).Assembly.ManifestModule.ModuleVersionId}; TraceId={Context.TraceId}; KernelId={Context.KernelId}; Thread={Environment.CurrentManagedThreadId}{Environment.NewLine}{Environment.StackTrace}");
            }

            LoggingEvent loggingEvent = BuildEvent(Level.Info, (string)null, null, null);

            loggingEvent.Properties[AuditPersistence.FIELD_CATEGORY] = (int)entry.Category;
            loggingEvent.Properties[AuditPersistence.FIELD_ACTION] = (int)entry.Action;
            loggingEvent.Properties[AuditPersistence.FIELD_RESULT] = (int)entry.Result;
            loggingEvent.Properties[AuditPersistence.FIELD_CLIENT] = (int)entry.Client;
            loggingEvent.Properties[AuditPersistence.FIELD_CLIENT_KEY] = entry.ClientKey ?? String.Empty;
            loggingEvent.Properties[AuditPersistence.FIELD_ENTITY] = entry.EntitySn;
            loggingEvent.Properties[AuditPersistence.FIELD_DATA_ID] = entry.DataId;
            loggingEvent.Properties[AuditPersistence.FIELD_DATA_STATUS] = entry.DataStatus.HasValue ? (int)entry.DataStatus.Value : -1;
            loggingEvent.Properties[AuditPersistence.FIELD_QUANTITY] = entry.Quantity;
            loggingEvent.Properties[AuditPersistence.FIELD_DURATION] = entry.DurationMs;
            loggingEvent.Properties[AuditPersistence.FIELD_DETAIL] = entry.Detail ?? String.Empty;

            logger.Log(loggingEvent);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public LogContext Context
        {
            get { return LogContext.Current; }
        }

        #region 工具类 - 日志等级

        /// <summary>
        /// 
        /// </summary>
        /// <param name="level"></param>
        /// <returns></returns>
        internal static LogLevel ToLogLevel(Level level)
        {
            int levelValue = level.Value;

            if (levelValue == Level.Debug.Value)
            {
                return LogLevel.DEBUG;
            }

            if (levelValue == Level.Info.Value)
            {
                return LogLevel.INFO;
            }

            if (levelValue == Level.Warn.Value)
            {
                return LogLevel.WARN;
            }

            if (levelValue == Level.Error.Value)
            {
                return LogLevel.ERROR;
            }

            if (levelValue == Level.Fatal.Value)
            {
                return LogLevel.FATAL;
            }

            return LogLevel.WARN;
        }

        #endregion
    }
}