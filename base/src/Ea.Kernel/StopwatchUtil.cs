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
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    internal static class StopwatchUtil
    {
        /// <summary>
        /// 每Tick含有多少个Timestamp
        /// </summary>
        private static readonly decimal TimestampsPerTick = Stopwatch.Frequency / Convert.ToDecimal(TimeSpan.TicksPerSecond);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stopwatch"></param>
        /// <returns></returns>
        public static long GetTicks()
        {
            return Convert.ToInt64(Math.Round(Stopwatch.GetTimestamp() / TimestampsPerTick));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        public static long ToTicks(long timestamp)
        {
            return Convert.ToInt64(Math.Round(timestamp / TimestampsPerTick));
        }

        /// <summary>
        /// 结束Timestamp - 开始Timestamp，差值转换为Ticks
        /// </summary>
        /// <param name="timestamp1">开始</param>
        /// <param name="timestamp2">结束</param>
        /// <returns></returns>
        public static long ToTicks(long timestamp1, long timestamp2)
        {
            return Convert.ToInt64(Math.Round((timestamp2 - timestamp1) / TimestampsPerTick));
        }
    }
}
