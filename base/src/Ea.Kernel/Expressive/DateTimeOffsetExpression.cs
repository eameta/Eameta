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
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DateTimeOffsetExpression : ValueExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "DateTimeOffset";

        private readonly DateTimeOffset value;

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffsetExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public DateTimeOffsetExpression(DateTimeOffset value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffset Value
        {
            get { return value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object ObjectValue => Value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void InnerSerialize( StringBuilder builder )
        {
            builder.Append(TOKEN).Append(Formatter.LEFT_BRACKET).Append('"').Append(Plain.Serialize(Value)).Append('"').Append(Formatter.RIGHT_BRACKET);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new DateTimeOffsetExpressionDisplayText(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new DateTimeOffsetExpression(value);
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
            return value;
        }
    }
}
