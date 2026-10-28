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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Globalization.Chinese
{
    /// <summary>
    /// 转换为人民币大写
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Text, ArgCount = 1)]
    public class ToRmbExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "ToRmb";

        /// <summary>
        /// 
        /// </summary>
        public ToRmbExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public ToRmbExpression(Expression value) : base(value)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Value
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Token
        {
            get { return TOKEN; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new ToRmbExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            object value = Value.EvaluateInternal(runningContext, expressionContext, typeof(object));
            if (value is Decimal dec)
            {
                return NumberUtil.ToRmb(dec);
            }
            else
            {
                return NumberUtil.ToRmb((decimal)Convert.ChangeType(value, TypeCode.Decimal));
            }
        }
    }
}
