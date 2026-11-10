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
    public static class PerformancePersistence
    {
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_COMMENT = "Comment";
        /// <summary>
        /// 消耗时长
        /// </summary>
        public const string FIELD_TIME_SPAN = "TimeSpan";

        /// <summary>
        /// 上级跨度Id（根跨度为0）
        /// </summary>
        public const string FIELD_PARENT_SPAN_ID = "ParentSpanId";
        /// <summary>
        /// 层级（根为0）
        /// </summary>
        public const string FIELD_LEVEL = "Level";
        /// <summary>
        /// 标签（逗号分隔）
        /// </summary>
        public const string FIELD_TAGS = "Tags";

        /// <summary>
        /// 日志事件属性：本次 trace 采集到的 span 集合（IReadOnlyList&lt;PerformanceSpan&gt;，对象直传，不序列化）
        /// </summary>
        public const string FIELD_SPANS = "Ea:PerformanceSpans";

        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_COMMENT_LENGTH = 200;
        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_TAGS_LENGTH = 500;
    }
}
