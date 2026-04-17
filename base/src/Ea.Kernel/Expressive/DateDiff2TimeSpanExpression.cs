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
    /// 获取两个日期时间的差额，并转换为TimeSpan
    /// </summary>
    [FunctionExpression(TOKEN, typeof(TimeSpan), Category = FunctionCategory.DateTime, ArgCount = 2)]
    public sealed class DateDiff2TimeSpanExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "DateDiff2TimeSpan";

        /// <summary>
        /// 
        /// </summary>
        public DateDiff2TimeSpanExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="part"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        public DateDiff2TimeSpanExpression(Expression start, Expression end) : base(start, end)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Start
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression End
        {
            get { return Children[1]; }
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
            return new DateDiff2TimeSpanExpression();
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
            DateTime start = Start.EvaluateInternal<DateTime>(runningContext, expressionContext);
            DateTime end = End.EvaluateInternal<DateTime>(runningContext, expressionContext);
            return end - start;
        }
    }
}
