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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Logging
{
    /// <summary>
    /// 日志文件信息
    /// </summary>
    public sealed class LogFileInfo
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="lastWriteTime"></param>
        /// <param name="size"></param>
        public LogFileInfo(string name, DateTime lastWriteTime, long size)
        {
            Name = name;
            LastWriteTime = lastWriteTime;
            Size = size;
        }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// 最后写入时间
        /// </summary>
        public DateTime LastWriteTime
        {
            get;
        }

        /// <summary>
        /// 文件大小
        /// </summary>
        public long Size
        {
            get;
        }
    }
}
