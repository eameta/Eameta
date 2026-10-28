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

using Ea.Expressive;
using Ea.Expressive.SystemParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 日期时间字段描述特征基类
    /// </summary>
    public sealed class DateTimeBfieldDescriptionAttribute : FieldBfieldDescriptionAttribute
    {
        private readonly DateTimePrecise precise;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="maxLength"></param>
        public DateTimeBfieldDescriptionAttribute(DateTimePrecise precise)
        {
            this.precise = precise;
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTimePrecise Precise
        {
            get { return precise; }
        }

        /// <summary>
        /// 绝对时间字段名的属性
        /// </summary>
        public string LinkedBfield
        {
            get;
            set;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override Expression GetInitialValue(Kernel kernel, FieldUsualValue value)
        {
            if (value == FieldUsualValue.Min)
            {
                return AbstractSystemParameter.BuildExpression<MinDateTimeParameter>();
            }
            else if (value == FieldUsualValue.Max)
            {
                return AbstractSystemParameter.BuildExpression<MaxDateTimeParameter>();
            }
            return null;
        }
    }
}
