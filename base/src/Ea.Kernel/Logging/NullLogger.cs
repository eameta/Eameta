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
using System.Diagnostics;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class NullLogger: ILogger
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly ILogger Instance = new NullLogger();

        /// <summary>
        /// 
        /// </summary>
        private NullLogger()
        {
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="message"></param>
        public void Debug(string message)
        {
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Debug(string message, Exception exception)
        {
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void DebugFormat(string format, params object[] args)
        {
        }


        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Debug(IMetaModel model, string message)
        {
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Debug(IMetaModel model, string message, Exception exception)
        {
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void DebugFormat(IMetaModel model, string format, params object[] args)
        {
        }

        /// <summary>
        /// 是否允许记录调试信息
        /// </summary>
        public bool IsDebugEnabled
        {
            get { return false; }
        }

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="message"></param>
        public void Info(string message)
        {
        }

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Info(string message, Exception exception)
        {
        }

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void InfoFormat(string format, params object[] args)
        {
        }


        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Info(IMetaModel model, string message)
        {
        }

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Info(IMetaModel model, string message, Exception exception)
        {
        }

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void InfoFormat(IMetaModel model, string format, params object[] args)
        {
        }

        /// <summary>
        /// 是否允许记录通知信息
        /// </summary>
        public bool IsInfoEnabled
        {
            get { return false; }
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="message"></param>
        public void Warn(string message)
        {
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Warn(string message, Exception exception)
        {
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void WarnFormat(string format, params object[] args)
        {
        }


        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Warn(IMetaModel model, string message)
        {
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Warn(IMetaModel model, string message, Exception exception)
        {
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void WarnFormat(IMetaModel model, string format, params object[] args)
        {
        }

        /// <summary>
        /// 是否允许记录警告信息
        /// </summary>
        public bool IsWarnEnabled
        {
            get { return false; }
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="message"></param>
        public void Error(string message)
        {
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="exception"></param>
        public void Error(Exception exception)
        {
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Error(string message, Exception exception)
        {
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        public void Error(string message, Exception exception, StackTrace stackTrace)
        {
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void ErrorFormat(string format, params object[] args)
        {
        }


        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Error(IMetaModel model, string message)
        {
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="exception"></param>
        public void Error(IMetaModel model, Exception exception)
        {
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Error(IMetaModel model, string message, Exception exception)
        {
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
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void ErrorFormat(IMetaModel model, string format, params object[] args)
        {
        }

        /// <summary>
        /// 是否允许记录错误信息
        /// </summary>
        public bool IsErrorEnabled
        {
            get { return false; }
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="message"></param>
        public void Fatal(string message)
        {
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Fatal(string message, Exception exception)
        {
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        public void Fatal(string message, Exception exception, StackTrace stackTrace)
        {
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void FatalFormat(string format, params object[] args)
        {
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        public void Fatal(IMetaModel model, string message)
        {
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public void Fatal(IMetaModel model, string message, Exception exception)
        {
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
        }

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public void FatalFormat(IMetaModel model, string format, params object[] args)
        {
        }

        /// <summary>
        /// 是否允许记录致命错误
        /// </summary>
        public bool IsFatalEnabled
        {
            get { return false; }
        }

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
        /// 
        /// </summary>
        public LogContext Context
        {
            get { return LogContext.Current; }
        }
    }
}
