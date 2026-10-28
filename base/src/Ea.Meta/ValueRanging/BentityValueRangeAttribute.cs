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
    public sealed class BentityValueRangeAttribute: ValueRangeAttribute
    {
        private readonly string initial;
        private readonly Type getterType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="initial"></param>
        /// <param name="getterType">可选类型获取器类型，实现<see cref="IBentityValueRangeBentityGetter"/>。</param>
        public BentityValueRangeAttribute(string initial, Type getterType)
        {
            this.initial = initial;
            this.getterType = getterType;
        }

        /// <summary>
        /// 初始值
        /// </summary>
        public string Initial
        {
            get { return initial; }
        }

        /// <summary>
        /// 可选类型获取器类型，实现<see cref="IBentityValueRangeBentityGetter"/>。
        /// </summary>
        public Type GetterType
        {
            get { return getterType; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override ValueRange ToRange(IRunningContext runningContext)
        {
            BentityValueRange range = new BentityValueRange();
            range.Initial = Initial;
            range.GetterType = GetterType;
            return range;
        }
    }
}
