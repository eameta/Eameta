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
    public sealed class EnumValueRangeAttribute: ValueRangeAttribute
    {
        private readonly Type enumType;
        private readonly object initial;
        private object[] includes;
        private object[] excludes;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumType"></param>
        /// <param name="initial"></param>
        /// <param name="max"></param>
        public EnumValueRangeAttribute(Type enumType, object initial)
        {
            this.enumType = enumType;
            this.initial = initial;
        }

        /// <summary>
        /// 枚举类型
        /// </summary>
        public Type EnumType
        {
            get { return enumType; }
        }

        /// <summary>
        /// 初始值
        /// </summary>
        public object Initial
        {
            get { return initial; }
        }

        /// <summary>
        /// 特殊包含可选值
        /// </summary>
        public object[] Includes
        {
            get { return includes; }
            set { includes = value; }
        }

        /// <summary>
        /// 特殊排除可选值
        /// </summary>
        public object[] Excludes
        {
            get { return excludes; }
            set { excludes = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override ValueRange ToRange(IRunningContext runningContext)
        {
            EnumValueRange range = new EnumValueRange();
            range.Initial = new TypedEnum(Initial);
            range.EnumType = EnumType;

            List<object> items = new List<object>();
            if (Includes != null && Includes.Length > 0)
            {
                items.AddRange(items);
            }
            else
            {
                items.AddRange(EnumUtil.GetValuesOrSingleValues(EnumType));
                if (Excludes != null)
                {
                    foreach(object exclude in Excludes)
                    {
                        items.Remove(exclude);
                    }
                }
            }

            range.SetItems(runningContext.Kernel, items);
            return range;
        }
    }
}
