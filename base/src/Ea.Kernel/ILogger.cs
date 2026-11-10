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
using System.Diagnostics;
using Ea.Data;
using Ea.Logging;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public interface ILogger
    {
        #region Debug

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="message"></param>
        void Debug(string message);

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        void Debug(string message, Exception exception);

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        void DebugFormat(string format, params object[] args);

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        void Debug(IMetaModel model, string message);

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        void Debug(IMetaModel model, string message, Exception exception);

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        void DebugFormat(IMetaModel model, string format, params object[] args);

        /// <summary>
        /// 是否允许记录调试信息
        /// </summary>
        bool IsDebugEnabled { get; }

        #endregion

        #region Info

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="message"></param>
        void Info(string message);

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        void Info(string message, Exception exception);

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        void InfoFormat(string format, params object[] args);

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        void Info(IMetaModel model, string message);

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        void Info(IMetaModel model, string message, Exception exception);

        /// <summary>
        /// 记录通知信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        void InfoFormat(IMetaModel model, string format, params object[] args);

        /// <summary>
        /// 是否允许记录通知信息
        /// </summary>
        bool IsInfoEnabled { get; }

        #endregion

        #region Warn

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="message"></param>
        void Warn(string message);

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        void Warn(string message, Exception exception);

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        void WarnFormat(string format, params object[] args);

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        void Warn(IMetaModel model, string message);

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        void Warn(IMetaModel model, string message, Exception exception);

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        void WarnFormat(IMetaModel model, string format, params object[] args);

        /// <summary>
        /// 是否允许记录警告信息
        /// </summary>
        bool IsWarnEnabled { get; }

        #endregion

        #region Error

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="message"></param>
        void Error(string message);

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="exception"></param>
        void Error(Exception exception);

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        void Error(string message, Exception exception);

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        void Error(string message, Exception exception, StackTrace stackTrace);

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        void ErrorFormat(string format, params object[] args);

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        void Error(IMetaModel model, string message);

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="exception"></param>
        void Error(IMetaModel model, Exception exception);

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        void Error(IMetaModel model, string message, Exception exception);

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        void Error(IMetaModel model, string message, Exception exception, StackTrace stackTrace);

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        void ErrorFormat(IMetaModel model, string format, params object[] args);

        /// <summary>
        /// 是否允许记录错误信息
        /// </summary>
        bool IsErrorEnabled { get; }

        #endregion

        #region Fatal

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="message"></param>
        void Fatal(string message);

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        void Fatal(string message, Exception exception);

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        void Fatal(string message, Exception exception, StackTrace stackTrace);

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        void FatalFormat(string format, params object[] args);

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        void Fatal(IMetaModel model, string message);

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        void Fatal(IMetaModel model, string message, Exception exception);

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="stackTrace"></param>
        void Fatal(IMetaModel model, string message, Exception exception, StackTrace stackTrace);

        /// <summary>
        /// 记录致命错误信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        void FatalFormat(IMetaModel model, string format, params object[] args);

        /// <summary>
        /// 是否允许记录致命错误
        /// </summary>
        bool IsFatalEnabled { get; }

        #endregion

        /// <summary>
        /// 日志上下文，用于存储当前与日志相关的信息
        /// </summary>
        LogContext Context { get; }

        #region 性能相关

        /// <summary>
        /// 开始计时
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="tags"></param>
        void Start(string comment, params string[] tags);

        /// <summary>
        /// 结束计时
        /// </summary>
        /// <returns>耗时（单位Ticks）</returns>
        long Stop();

        /// <summary>
        /// 开始且结束计时（仅用于打点时间）
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="tags"></param>
        void StartStop(string comment, params string[] tags);

        /// <summary>
        /// 写入一条性能日志（包含本次收集的耗时项树及标签聚合，与Start、Stop配合使用）
        /// </summary>
        /// <param name="comment"></param>
        void Timeconsuming(string comment);

        #endregion

        #region 跟踪

        /// <summary>
        /// 跟踪开始
        /// </summary>
        /// <param name="brief"></param>
        void TraceStart(string brief);

        /// <summary>
        /// 跟踪结束
        /// </summary>
        void TraceEnd();

        /// <summary>
        /// 跟踪请求
        /// </summary>
        /// <param name="request"></param>
        void TraceRequest(string request);

        /// <summary>
        /// 跟踪响应
        /// </summary>
        /// <param name="response"></param>
        void TraceResponse(string response);

        /// <summary>
        /// 请求
        /// </summary>
        /// <param name="path"></param>
        /// <param name="method"></param>
        /// <param name="userAgent"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        void Request(string path, string method, string userAgent, string request, string response);

        #endregion

        #region 审核日志

        /// <summary>
        /// 记录审核日志（增删改、导入、导出、打印等）
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="action"></param>
        /// <param name="dataStatus"></param>
        /// <param name="quantity"></param>
        /// <param name="detail"></param>
        /// <example>
        /// 导出实现接入时调用（每次导出一条汇总）：
        /// <code>
        /// Logger.Audit(AuditEntry.ForData(new DataKey(entitySn, Comb.Empty), AuditAction.Export, null, rows.Count, detailJson));
        /// </code>
        /// </example>
        /// <summary>
        /// 记录审核日志
        /// </summary>
        /// <param name="entry"></param>
        void Audit(AuditEntry entry);

        #endregion

        #region 查询

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="timeconsuming"></param>
        void Sql(string sql, long timeconsuming);

        #endregion
    }
}