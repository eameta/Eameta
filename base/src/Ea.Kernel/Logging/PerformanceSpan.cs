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
    /// 性能日志跨度记录（一个 Activity 对应一条）
    /// </summary>
    public sealed class PerformanceSpan
    {
        /// <summary>
        /// 跟踪Id（与请求日志一致的Comb）
        /// </summary>
        public Comb TraceId
        {
            get;
            set;
        }

        /// <summary>
        /// 跨度Id（ActivitySpanId的8字节转long）
        /// </summary>
        public long SpanId
        {
            get;
            set;
        }

        /// <summary>
        /// 上级跨度Id（根跨度为0）
        /// </summary>
        public long ParentSpanId
        {
            get;
            set;
        }

        /// <summary>
        /// 备注（Activity显示名）
        /// </summary>
        public string Comment
        {
            get;
            set;
        }

        /// <summary>
        /// 标签
        /// </summary>
        public string[] Tags
        {
            get;
            set;
        }

        /// <summary>
        /// 开始时间（本地时间Ticks）
        /// </summary>
        public long StartTicks
        {
            get;
            set;
        }

        /// <summary>
        /// 耗时（Ticks）
        /// </summary>
        public long DurationTicks
        {
            get;
            set;
        }

        /// <summary>
        /// 层级（根为0）
        /// </summary>
        public int Level
        {
            get;
            set;
        }

        /// <summary>
        /// 线程名
        /// </summary>
        public string ThreadName
        {
            get;
            set;
        }

        /// <summary>
        /// 结束时间（本地时间Ticks）
        /// </summary>
        public long EndTicks
        {
            get { return StartTicks + DurationTicks; }
        }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime
        {
            get { return new DateTime(StartTicks, DateTimeKind.Local); }
        }

        /// <summary>
        /// 耗时
        /// </summary>
        public TimeSpan Duration
        {
            get { return new TimeSpan(DurationTicks); }
        }
    }
}
