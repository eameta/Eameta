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

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 条件关联，除常规的连接条件外还有补充条件的连接，另外也有针对子句的Where条件
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Data, ArgCount = 3)]
    public class ConditionalJoinExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "ConditionalJoin";

        /// <summary>
        /// 
        /// </summary>
        public ConditionalJoinExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <param name="joinCondition"></param>
        /// <param name="condition"></param>
        public ConditionalJoinExpression(string joinPrefix, Expression joinCondition, Expression condition) : base(new StringExpression(joinPrefix), joinCondition, condition)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public StringExpression JoinPrefix
        {
            get { return (StringExpression)Children[0]; }
        }

        /// <summary>
        /// 关联补充条件
        /// </summary>
        public Expression JoinCondition
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// Where条件
        /// </summary>
        public Expression Condition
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
            return new ConditionalJoinExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(TokenDisplayText);

            builder.Append(ExpressionBracketDisplayText.Left);
            // JoinPrefix
            JoinPrefix.WriteDisplayText(builder, options);
            // JoinCondition
            builder.Append(ExpressionCommaDisplayText.Instance);
            builder.Append(new StringExpressionDisplayText(JoinCondition.ToString()));
            // Condition
            builder.Append(ExpressionCommaDisplayText.Instance);
            builder.Append(new StringExpressionDisplayText(Condition.ToString()));

            builder.Append(ExpressionBracketDisplayText.Right);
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
            // 不支持估值，只支持查询
            throw new NotSupportedException();
        }
    }
}
