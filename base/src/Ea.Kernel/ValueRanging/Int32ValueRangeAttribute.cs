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

namespace Ea.ValueRanging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int32ValueRangeAttribute: ValueRangeAttribute
    {
        private readonly int initial;
        private readonly int min;
        private readonly int max;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="initial"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        public Int32ValueRangeAttribute(int initial, int min, int max)
        {
            this.initial = initial;
            this.min = min;
            this.max = max;
        }

        /// <summary>
        /// 初始值
        /// </summary>
        public int Initial
        {
            get { return initial; }
        }

        /// <summary>
        /// 最小值
        /// </summary>
        public int Min
        {
            get { return min; }
        }

        /// <summary>
        /// 最大值
        /// </summary>
        public int Max
        {
            get { return max; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override ValueRange ToRange(IRunningContext runningContext)
        {
            Int32ValueRange range = new Int32ValueRange();
            range.Initial = Initial;
            range.Min = Min;
            range.Max = Max;
            return range;
        }
    }
}
