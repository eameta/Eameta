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
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    sealed class NullLoggerFactory: ILoggerFactory
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public ILogger Create(Type type)
        {
            return NullLogger.Instance;
        }

        /// <summary>
        /// 将缓冲中的日志全部写入
        /// </summary>
        public void FlushBuffers()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            return GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetBackupFiles()
        {
            return new LogFileInfo[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetRequestBackupFiles()
        {
            return new LogFileInfo[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetPerformanceBackupFiles()
        {
            return new LogFileInfo[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetSqlBackupFiles()
        {
            return new LogFileInfo[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetAuditBackupFiles()
        {
            return new LogFileInfo[0];
        }
    }
}
