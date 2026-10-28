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
using Ea.Expressive;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Usual, ArgCount = 2)]
    public sealed class LikeExpression : InfixExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "like";

        /// <summary>
        /// 
        /// </summary>
        public LikeExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="pattern"></param>
        public LikeExpression(Expression target, Expression pattern)
            : base(target, pattern)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetVariable"></param>
        /// <param name="mode"></param>
        /// <param name="pattern"></param>
        public LikeExpression(string targetVariable, LikeMatchMode mode, string pattern)
            : base(new VariableExpression(targetVariable), CreatePattern(mode, pattern))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetVariable"></param>
        /// <param name="mode"></param>
        /// <param name="pattern"></param>
        public LikeExpression(Expression targetVariable, LikeMatchMode mode, string pattern)
            : base(targetVariable, CreatePattern(mode, pattern))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="pattern"></param>
        /// <returns></returns>
        private static StringExpression CreatePattern(LikeMatchMode mode, string pattern)
        {
            switch (mode)
            {
                case LikeMatchMode.Any:
                    return new StringExpression(string.Concat("%", pattern, "%"));

                case LikeMatchMode.Start:
                    return new StringExpression(string.Concat(pattern, "%"));

                case LikeMatchMode.End:
                    return new StringExpression(string.Concat("%", pattern));

                case LikeMatchMode.Advance:
                    return new StringExpression(pattern);

                default:
                    throw new NotSupportedException(mode.ToString());
            }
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
        public Expression Pattern
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new LikeExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool HasBracket => false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            string targetValue = Left.Evaluate<string>(runningContext, expressionContext);
            string patternValue = Pattern.Evaluate<string>(runningContext, expressionContext);

            if (string.IsNullOrEmpty(patternValue))
            {
                return true;
            }

            if (patternValue.StartsWith("%"))
            {
                if (patternValue.EndsWith("%"))
                {
                    return targetValue.Contains(patternValue.Trim('%'), StringComparison.OrdinalIgnoreCase);
                }
                else
                {
                    return targetValue.EndsWith(patternValue.Trim('%'), StringComparison.OrdinalIgnoreCase);
                }
            }
            else
            {
                if (patternValue.EndsWith("%"))
                {
                    return targetValue.StartsWith(patternValue.Trim('%'), StringComparison.OrdinalIgnoreCase);
                }
                else
                {
                    return string.Equals(targetValue, patternValue, StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            Left.WriteDisplayText(builder, options);
            builder.Append(new LikeExpressionDisplayText(this));
        }
    }
}