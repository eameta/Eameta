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
    public sealed class TypeValueRangeAttribute: ValueRangeAttribute
    {
        private readonly Type initial;
        private readonly Type getterType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="initial"></param>
        /// <param name="getterType">可选类型获取器类型，实现<see cref="ITypeValueRangeTypeGetter"/>。</param>
        public TypeValueRangeAttribute(Type initial, Type getterType)
        {
            this.initial = initial;
            this.getterType = getterType;
        }

        /// <summary>
        /// 初始值
        /// </summary>
        public Type Initial
        {
            get { return initial; }
        }

        /// <summary>
        /// 可选类型获取器类型，实现<see cref="ITypeValueRangeTypeGetter"/>。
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
            TypeValueRange range = new TypeValueRange();
            range.Initial = Initial;
            range.GetterType = GetterType;
            range.SetItems(runningContext.Kernel, runningContext.Kernel.CreateInstance<ITypeValueRangeTypeGetter>(GetterType).Get(runningContext));
            return range;
        }
    }
}
