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

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public static class CommonPersistence
    {
        /// <summary>
        /// 
        /// </summary>
        public const string ENTITY_NAME = "Log";
        /// <summary>
        /// 
        /// </summary>
        public const string ENTITY_DETAIL_NAME = "LogDetail";

        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_ID = "Id";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_RUNNING_NUMBER = "RunningNumber";
        /// <summary>
        /// 日期时间，实际采用long存储ticks，提高精度
        /// </summary>
        public const string FIELD_DATE = "Date";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_THREAD = "Thread";
        /// <summary>
        /// 进程唯一标识（应用程序启动唯一标识，重启应用程序池时改变）
        /// </summary>
        public const string FIELD_PROCESS_ID = "ProcessId";
        /// <summary>
        /// 内核运行唯一标识（每次内核实例化时都不相同，是运行Id）
        /// </summary>
        public const string FIELD_KERNEL_ID = "KernelId";
        /// <summary>
        /// 跟踪Id
        /// </summary>
        public const string FIELD_TRACE_ID = "TraceId";
        /// <summary>
        /// 跨度Id
        /// </summary>
        public const string FIELD_SPAN_ID = "SpanId";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_IDENTITY_ID = "IdentityId";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_USER_KEY = "UserKey";

        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_THREAD_LENGTH = 30;
        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_USER_KEY_LENGTH = 50;

        /// <summary>
        /// 
        /// </summary>
        public const string ENTITY_INFO = "Info";
        /// <summary>
        /// 
        /// </summary>
        public const string INFO_FIELD_COUNTER = "Counter";


        /// <summary>
        /// 跟踪Id
        /// </summary>
        public const string PROPERTY_TRACE_ID = "Ea:TraceId";
        /// <summary>
        /// 跨度Id
        /// </summary>
        public const string PROPERTY_SPAN_ID = "Ea:SpanId";

    }
}
