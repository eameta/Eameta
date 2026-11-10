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

using Ea.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace Ea.Logging
{
    /// <summary>
    /// 侦听型日志记录器，封装原本的日志功能，但拦截收集日志
    /// </summary>
    public sealed class InterceptLogger: ILogger
    {
        private readonly ILogger actual;
        private readonly StringBuilder builder;
        private LogLevel level = LogLevel.ALL;

        /// <summary>
        /// 侦听型日志记录器，封装原本的日志功能，但拦截收集日志
        /// </summary>
        /// <param name="actual"></param>
        public InterceptLogger(ILogger actual)
            : this(actual, new StringBuilder())
        {
        }

        /// <summary>
        /// 侦听型日志记录器，封装原本的日志功能，但拦截收集日志
        /// </summary>
        /// <param name="actual"></param>
        /// <param name="builder"></param>
        public InterceptLogger(ILogger actual, StringBuilder builder)
        {
            ArgumentValidation.CheckNull("actual", actual);
            ArgumentValidation.CheckNull("builder", builder);
            this.actual = actual;
            this.builder = builder;
        }

        /// <summary>
        /// 
        /// </summary>
        public LogLevel Level
        {
            get { return level; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        private void SetLevel(LogLevel value)
        {
            if (value < level)
            {
                level = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public LogContext Context
        {
            get { return actual.Context; }
        }

        #region 常规记录方法实现

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="message"></param>
        public void Debug(string message)
        {
            actual.Debug(message);
            LogUtil.DebugInternal(builder, message, null);
            SetLevel(LogLevel.DEBUG);
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Debug(string message, Exception exception)
        {
            actual.Debug(message, exception);
            LogUtil.DebugInternal(builder, message, exception, null);
            SetLevel(LogLevel.DEBUG);
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void DebugFormat(string format, params object[] args)
        {
            actual.DebugFormat(format, args);
            LogUtil.DebugInternal(builder, string.Format(format, args), null);
            SetLevel(LogLevel.DEBUG);
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Debug(IMetaModel model, string message)
        {
            actual.Debug(message);
            LogUtil.DebugInternal(builder, message, model);
            SetLevel(LogLevel.DEBUG);
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Debug(IMetaModel model, string message, Exception exception)
        {
            actual.Debug(message, exception);
            LogUtil.DebugInternal(builder, message, exception, model);
            SetLevel(LogLevel.DEBUG);
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void DebugFormat(IMetaModel model, string format, params object[] args)
        {
            actual.DebugFormat(format, args);
            LogUtil.DebugInternal(builder, string.Format(format, args), model);
            SetLevel(LogLevel.DEBUG);
        }

        /// <summary>
        /// 是否允许记录调试信息
        /// </summary>
        public bool IsDebugEnabled
        {
            get { return actual.IsDebugEnabled; }
        }

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="message"></param>
        public void Info(string message)
        {
            actual.Info(message);
            LogUtil.InfoInternal(builder, message, null);
            SetLevel(LogLevel.INFO);
        }

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Info(string message, Exception exception)
        {
            actual.Info(message, exception);
            LogUtil.InfoInternal(builder, message, exception, null);
            SetLevel(LogLevel.INFO);
        }

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
// ReSharper disable MethodOverloadWithOptionalParameter
        public void InfoFormat(string format, params object[] args)
// ReSharper restore MethodOverloadWithOptionalParameter
        {
            actual.InfoFormat(format, args);
            LogUtil.InfoInternal(builder, string.Format(format, args), null);
            SetLevel(LogLevel.INFO);
        }

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Info(IMetaModel model, string message)
        {
            actual.Info(message);
            LogUtil.InfoInternal(builder, message, model);
            SetLevel(LogLevel.INFO);
        }

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Info(IMetaModel model, string message, Exception exception)
        {
            actual.Info(message, exception);
            LogUtil.InfoInternal(builder, message, exception, model);
            SetLevel(LogLevel.INFO);
        }

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
// ReSharper disable MethodOverloadWithOptionalParameter
        public void InfoFormat(IMetaModel model, string format, params object[] args)
// ReSharper restore MethodOverloadWithOptionalParameter
        {
            actual.InfoFormat(format, args);
            LogUtil.InfoInternal(builder, string.Format(format, args), model);
            SetLevel(LogLevel.INFO);
        }

        /// <summary>
        /// 是否允许记录通知信息
        /// </summary>
        public bool IsInfoEnabled
        {
            get { return actual.IsInfoEnabled; }
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="message"></param>
        public void Warn(string message)
        {
            actual.Warn(message);
            LogUtil.WarnInternal(builder, message, null);
            SetLevel(LogLevel.WARN);
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Warn(string message, Exception exception)
        {
            actual.Warn(message, exception);
            LogUtil.WarnInternal(builder, message, exception, null);
            SetLevel(LogLevel.WARN);
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
// ReSharper disable MethodOverloadWithOptionalParameter
        public void WarnFormat(string format, params object[] args)
// ReSharper restore MethodOverloadWithOptionalParameter
        {
            actual.WarnFormat(format, args);
            LogUtil.WarnInternal(builder, string.Format(format, args), null);
            SetLevel(LogLevel.WARN);
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Warn(IMetaModel model, string message)
        {
            actual.Warn(message);
            LogUtil.WarnInternal(builder, message, model);
            SetLevel(LogLevel.WARN);
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Warn(IMetaModel model, string message, Exception exception)
        {
            actual.Warn(message, exception);
            LogUtil.WarnInternal(builder, message, exception, model);
            SetLevel(LogLevel.WARN);
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
// ReSharper disable MethodOverloadWithOptionalParameter
        public void WarnFormat(IMetaModel model, string format, params object[] args)
// ReSharper restore MethodOverloadWithOptionalParameter
        {
            actual.WarnFormat(format, args);
            LogUtil.WarnInternal(builder, string.Format(format, args), model);
            SetLevel(LogLevel.WARN);
        }

        /// <summary>
        /// 是否允许记录警告信息
        /// </summary>
        public bool IsWarnEnabled
        {
            get { return actual.IsWarnEnabled; }
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="message"></param>
        public void Error(string message)
        {
            actual.Error(message);
            LogUtil.ErrorInternal(builder, message, null);
            SetLevel(LogLevel.ERROR);
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="exception"></param>
        public void Error(Exception exception)
        {
            actual.Error(exception.Message, exception);
            LogUtil.ErrorInternal(builder, exception.Message, exception, null);
            SetLevel(LogLevel.ERROR);
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Error(string message, Exception exception)
        {
            actual.Error(message, exception);
            LogUtil.ErrorInternal(builder, message, exception, null);
            SetLevel(LogLevel.ERROR);
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        public void Error(string message, Exception exception, StackTrace stackTrace)
        {
            actual.Error(message, exception, stackTrace);
            LogUtil.ErrorInternal(builder, message, exception, stackTrace, null);
            SetLevel(LogLevel.ERROR);
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
// ReSharper disable MethodOverloadWithOptionalParameter
        public void ErrorFormat(string format, params object[] args)
// ReSharper restore MethodOverloadWithOptionalParameter
        {
            actual.ErrorFormat(format, args);
            LogUtil.ErrorInternal(builder, string.Format(format, args), null);
            SetLevel(LogLevel.ERROR);
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Error(IMetaModel model, string message)
        {
            actual.Error(message);
            LogUtil.ErrorInternal(builder, message, model);
            SetLevel(LogLevel.ERROR);
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="exception"></param>
        public void Error(IMetaModel model, Exception exception)
        {
            actual.Error(exception.Message, exception);
            LogUtil.ErrorInternal(builder, exception.Message, exception, model);
            SetLevel(LogLevel.ERROR);
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Error(IMetaModel model, string message, Exception exception)
        {
            actual.Error(message, exception);
            LogUtil.ErrorInternal(builder, message, exception, model);
            SetLevel(LogLevel.ERROR);
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        public void Error(IMetaModel model, string message, Exception exception, StackTrace stackTrace)
        {
            actual.Error(message, exception, stackTrace);
            LogUtil.ErrorInternal(builder, message, exception, stackTrace, model);
            SetLevel(LogLevel.ERROR);
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
// ReSharper disable MethodOverloadWithOptionalParameter
        public void ErrorFormat(IMetaModel model, string format, params object[] args)
// ReSharper restore MethodOverloadWithOptionalParameter
        {
            actual.ErrorFormat(format, args);
            LogUtil.ErrorInternal(builder, string.Format(format, args), model);
            SetLevel(LogLevel.ERROR);
        }

        /// <summary>
        /// 是否允许记录错误信息
        /// </summary>
        public bool IsErrorEnabled
        {
            get { return actual.IsErrorEnabled; }
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="message"></param>
        public void Fatal(string message)
        {
            actual.Fatal(message);
            LogUtil.FatalInternal(builder, message, null);
            SetLevel(LogLevel.FATAL);
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Fatal(string message, Exception exception)
        {
            actual.Fatal(message, exception);
            LogUtil.FatalInternal(builder, message, exception, null);
            SetLevel(LogLevel.FATAL);
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        public void Fatal(string message, Exception exception, StackTrace stackTrace)
        {
            actual.Fatal(message, exception, stackTrace);
            LogUtil.FatalInternal(builder, message, exception, stackTrace, null);
            SetLevel(LogLevel.FATAL);
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
// ReSharper disable MethodOverloadWithOptionalParameter
        public void FatalFormat(string format, params object[] args)
// ReSharper restore MethodOverloadWithOptionalParameter
        {
            actual.FatalFormat(format, args);
            LogUtil.FatalInternal(builder, string.Format(format, args), null);
            SetLevel(LogLevel.FATAL);
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Fatal(IMetaModel model, string message)
        {
            actual.Fatal(message);
            LogUtil.FatalInternal(builder, message, model);
            SetLevel(LogLevel.FATAL);
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Fatal(IMetaModel model, string message, Exception exception)
        {
            actual.Fatal(message, exception);
            LogUtil.FatalInternal(builder, message, exception, model);
            SetLevel(LogLevel.FATAL);
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        public void Fatal(IMetaModel model, string message, Exception exception, StackTrace stackTrace)
        {
            actual.Fatal(message, exception, stackTrace);
            LogUtil.FatalInternal(builder, message, exception, stackTrace, model);
            SetLevel(LogLevel.FATAL);
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void FatalFormat(IMetaModel model, string format, params object[] args)
        {
            actual.FatalFormat(format, args);
            LogUtil.FatalInternal(builder, string.Format(format, args), model);
            SetLevel(LogLevel.FATAL);
        }

        /// <summary>
        /// 是否允许记录致命错误
        /// </summary>
        public bool IsFatalEnabled
        {
            get { return actual.IsFatalEnabled; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="tags"></param>
        public void Start(string comment, params string[] tags)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long Stop()
        {
            return 0L;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="tags"></param>
        public void StartStop(string comment, params string[] tags)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        public void Timeconsuming(string comment)
        {
        }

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
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="timeconsuming"></param>
        public void Sql(string sql, long timeconsuming)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="action"></param>
        /// <param name="dataStatus"></param>
        /// <param name="quantity"></param>
        /// <param name="detail"></param>
        public void Audit(AuditEntry entry)
        {
        }

        /// <summary>
        /// 是否为空
        /// </summary>
        public bool IsEmpty
        {
            get { return builder.Length == 0; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return builder.ToString();
        }

        #region 私有工具类

        /// <summary>
        /// 日志工具类
        /// </summary>
        private static class LogUtil
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="content"></param>
            /// <param name="model"></param>
            internal static void DebugInternal(StringBuilder builder, string content, IMetaModel model)
            {
                LogInternal(builder, LogItem.LEVEL_DEBUG, content, null, model);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="message"></param>
            /// <param name="exception"></param>
            /// <param name="model"></param>
            internal static void DebugInternal(StringBuilder builder, string message, Exception exception, IMetaModel model)
            {
                LogInternal(builder, LogItem.LEVEL_DEBUG, message, exception, null, model);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="content"></param>
            /// <param name="model"></param>
            internal static void InfoInternal(StringBuilder builder, string content, IMetaModel model)
            {
                LogInternal(builder, LogItem.LEVEL_INFO, content, null, model);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="message"></param>
            /// <param name="exception"></param>
            /// <param name="model"></param>
            internal static void InfoInternal(StringBuilder builder, string message, Exception exception, IMetaModel model)
            {
                LogInternal(builder, LogItem.LEVEL_INFO, message, exception, null, model);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="content"></param>
            /// <param name="model"></param>
            internal static void WarnInternal(StringBuilder builder, string content, IMetaModel model)
            {
                LogInternal(builder, LogItem.LEVEL_WARN, content, null, model);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="message"></param>
            /// <param name="exception"></param>
            /// <param name="model"></param>
            internal static void WarnInternal(StringBuilder builder, string message, Exception exception, IMetaModel model)
            {
                LogInternal(builder, LogItem.LEVEL_WARN, message, exception, null, model);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="content"></param>
            /// <param name="model"></param>
            internal static void ErrorInternal(StringBuilder builder, string content, IMetaModel model)
            {
                LogInternal(builder, LogItem.LEVEL_ERROR, content, null, model);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="message"></param>
            /// <param name="exception"></param>
            /// <param name="model"></param>
            internal static void ErrorInternal(StringBuilder builder, string message, Exception exception, IMetaModel model)
            {
                LogInternal(builder, LogItem.LEVEL_ERROR, message, exception, null, model);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="message"></param>
            /// <param name="exception"></param>
            /// <param name="stackTrace"></param>
            /// <param name="model"></param>
            internal static void ErrorInternal(StringBuilder builder, string message, Exception exception, StackTrace stackTrace, IMetaModel model)
            {
                LogInternal(builder, LogItem.LEVEL_ERROR, message, exception, stackTrace, model);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="content"></param>
            /// <param name="model"></param>
            internal static void FatalInternal(StringBuilder builder, string content, IMetaModel model)
            {
                LogInternal(builder, LogItem.LEVEL_FATAL, content, null, model);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="message"></param>
            /// <param name="exception"></param>
            /// <param name="model"></param>
            internal static void FatalInternal(StringBuilder builder, string message, Exception exception, IMetaModel model)
            {
                LogInternal(builder, LogItem.LEVEL_FATAL, message, exception, null, model);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="message"></param>
            /// <param name="exception"></param>
            /// <param name="stackTrace"></param>
            /// <param name="model"></param>
            internal static void FatalInternal(StringBuilder builder, string message, Exception exception, StackTrace stackTrace, IMetaModel model)
            {
                LogInternal(builder, LogItem.LEVEL_FATAL, message, exception, stackTrace, model);
            }

            #region 私有方法

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="level"></param>
            /// <param name="message"></param>
            /// <param name="exception"></param>
            /// <param name="stackTrace"></param>
            /// <param name="model"></param>
            internal static void LogInternal(StringBuilder builder, string level, string message, Exception exception, StackTrace stackTrace, IMetaModel model)
            {
                string content;
                if (exception != null)
                {
                    content = string.Concat(message, Environment.NewLine, "--- EXCEPTION STACK ---", Environment.NewLine, EaException.MessageAndStack(exception));
                }
                else
                {
                    content = message;
                }
                LogInternal(builder, level, content, stackTrace == null ? null : stackTrace.ToString(), model);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="level"></param>
            /// <param name="content"></param>
            /// <param name="stackTrace"></param>
            /// <param name="model"></param>
            private static void LogInternal(StringBuilder builder, string level, string content, string stackTrace, IMetaModel model)
            {
                Thread thread = Thread.CurrentThread;
                // 这里创建StringBuilder来组装Log内容，避免多线程并发写入日志导致日志结构混乱的错误。
                StringBuilder onceBuilder = new StringBuilder();
                onceBuilder.Append(DateTimeUtil.PreciseNow().ToString("yyyy-MM-dd HH:mm:ss,fff"))
                    .Append(" [").Append(thread.Name ?? Plain.Serialize(thread.ManagedThreadId)).Append("]")
                    .Append(" ").Append(level);
                if (model != null)
                {
                    onceBuilder.Append(" ").AppendFormat("{0}::{1}", MetaUtil.GetPrimary(model).MetaModelSource, MetaUtil.BuildKey(model));
                }
                onceBuilder.Append(" ").Append(content)
                    .AppendLine();
                if (stackTrace != null)
                {
                    onceBuilder.AppendLine(stackTrace);
                }
                builder.Append(onceBuilder.ToString());
            }

            #endregion
        }

        #endregion
    }
}
