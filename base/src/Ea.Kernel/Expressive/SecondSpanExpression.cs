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
    /// 获取日期时间1到日期时间2的秒数（返回值为32位整数）
    /// </summary>
    [FunctionExpression(TOKEN, typeof(int), Category = FunctionCategory.DateTime, ArgCount = 2)]
    public sealed class SecondSpanExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "SecondSpan";

        /// <summary>
        /// 
        /// </summary>
        public SecondSpanExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="datetime1"></param>
        /// <param name="datetime2"></param>
        public SecondSpanExpression(Expression datetime1, Expression datetime2) : base(datetime1, datetime2)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression DateTime1
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression DateTime2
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
            return new SecondSpanExpression();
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
            DateTime dateTime1 = DateTime1.EvaluateInternal<DateTime>(runningContext, expressionContext);
            DateTime dateTime2 = DateTime2.EvaluateInternal<DateTime>(runningContext, expressionContext);
            double totalSeconds = Math.Floor((dateTime2 - dateTime1).TotalSeconds);

            if (totalSeconds >= int.MaxValue)
            {
                return int.MaxValue;
            }
            else if (totalSeconds <= int.MinValue)
            {
                return int.MinValue;
            }

            return Convert.ToInt32(totalSeconds);
        }
    }
}
