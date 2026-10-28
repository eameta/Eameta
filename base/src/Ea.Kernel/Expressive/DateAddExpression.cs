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

namespace Ea.Expressive
{
    /// <summary>
    /// 日期时间加和
    /// </summary>
    [FunctionExpression(TOKEN, typeof(DateTime), Category = FunctionCategory.DateTime, ArgCount = 3)]
    public sealed class DateAddExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "DateAdd";

        /// <summary>
        /// 
        /// </summary>
        public DateAddExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="part"></param>
        /// <param name="number"></param>
        /// <param name="dateTime"></param>
        public DateAddExpression(Expression part, Expression number, Expression dateTime) : base(part, number, dateTime)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Part
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Number
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression DateTime
        {
            get { return Children[2]; }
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
            return new DateAddExpression();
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
            decimal number = Number.EvaluateInternal<Decimal>(runningContext, expressionContext);
            DateTime dateTime = DateTime.EvaluateInternal<DateTime>(runningContext, expressionContext);
            string part = Part.EvaluateInternal<string>(runningContext, expressionContext).ToLowerInvariant();

            switch (part)
            {
                case "day":
                    return dateTime.AddDays(Convert.ToDouble(number));

                case "hour":
                    return dateTime.AddHours(Convert.ToDouble(number));

                case "minute":
                    return dateTime.AddMinutes(Convert.ToDouble(number));

                case "second":
                    return dateTime.AddSeconds(Convert.ToDouble(number));

                case "month":
                    return dateTime.AddMonths(Convert.ToInt32(number));

                case "week":
                    return dateTime.AddDays(Convert.ToInt32(number) * 7);

                case "year":
                    return dateTime.AddYears(Convert.ToInt32(number));

                default:
                    throw new NotSupportedException(part);
            }
        }
    }
}
