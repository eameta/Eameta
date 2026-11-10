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

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public interface ILoggerFactory
    {
        /// <summary>
        /// 创建日志记录器
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        ILogger Create(Type type);

        /// <summary>
        /// 将缓冲中的日志全部写入
        /// </summary>
        void FlushBuffers();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        string Inspect();

        /// <summary>
        /// 获取日志备份名
        /// </summary>
        /// <returns></returns>
        LogFileInfo[] GetBackupFiles();

        /// <summary>
        /// 获取请求日志备份名
        /// </summary>
        /// <returns></returns>
        LogFileInfo[] GetRequestBackupFiles();

        /// <summary>
        /// 获取性能日志备份名
        /// </summary>
        /// <returns></returns>
        LogFileInfo[] GetPerformanceBackupFiles();

        /// <summary>
        /// 获取SQL日志备份名
        /// </summary>
        /// <returns></returns>
        LogFileInfo[] GetSqlBackupFiles();

        /// <summary>
        /// 获取审核日志备份名
        /// </summary>
        /// <returns></returns>
        LogFileInfo[] GetAuditBackupFiles();
    }
}