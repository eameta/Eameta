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
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SubtractExpression : ArithmeticExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string OPERATOR = "-";

        /// <summary>
        /// 
        /// </summary>
        internal SubtractExpression()
        {
        }
                
        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        public SubtractExpression( Expression left, Expression right )
            : base( left, right )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Operator
        {
            get { return OPERATOR; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override ArithmeticOperator EnumOperator => ArithmeticOperator.Subtract;

        /// <summary>
        /// 
        /// </summary>
        internal override OperatorPriority Priority
        {
            get { return OperatorPriority.Fourth; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new SubtractExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runnningContext"></param>
        /// <param name="resultType"></param>
        /// <param name="leftValue"></param>
        /// <param name="rightValue"></param>
        /// <returns></returns>
        protected override object Evaluate(IRunningContext runnningContext, Type resultType, object leftValue, object rightValue)
        {
            return Convert.ChangeType(Convert.ToDecimal(leftValue) - Convert.ToDecimal(rightValue), resultType);
        }
    }
}
