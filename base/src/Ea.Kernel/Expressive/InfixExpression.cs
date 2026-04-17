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
    /// 中缀函数基类
    /// </summary>
    public abstract class InfixExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        protected InfixExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        protected InfixExpression(params Expression[] children)
            : base(children)
        {
            // 中缀函数必须有左表达式
            if (children.Length == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(children), "Infix function must has left arg.");
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="args"></param>
        protected InfixExpression(Expression left, params Expression[] args)
            : base(ToArray(left, args))
        {
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression1"></param>
        /// <param name="expressions"></param>
        /// <returns></returns>
        private static Expression[] ToArray(Expression expression1, Expression[] expressions)
        {
            Expression[] results = new Expression[expressions.Length + 1];
            results[0] = expression1;
            if (expressions.Length > 0)
            {
                Array.Copy(expressions, 0, results, 1, expressions.Length);
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Left
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Expression[] GetRights()
        {
            Expression[] rights = new Expression[Children.Count - 1];
            for(int i = 1; i < Children.Count; i++)
            {
                rights[i - 1] = Children[i];
            }
            return rights;
        }

        /// <summary>
        /// 是否带括号
        /// </summary>
        protected virtual bool HasBracket
        {
            get => true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override sealed void InnerSerialize(StringBuilder builder)
        {
            Left.Serialize(builder);
            builder.Append(Formatter.SPACE_CHAR).Append(Token).Append(Formatter.SPACE_CHAR);
            if (HasBracket)
            {
                builder.Append(Formatter.LEFT_BRACKET_CHAR);
            }
            bool first = true;
            bool secondary = true;
            foreach (Expression child in Children)
            {
                if (first)
                {
                    first = false;
                    continue;
                }

                if (secondary)
                {
                    secondary = false;
                }
                else
                {
                    builder.Append(Formatter.COMMA_SPACE);
                }
                child.Serialize(builder);
            }
            if (HasBracket)
            {
                builder.Append(Formatter.RIGHT_BRACKET_CHAR);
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
            builder.Append(new FunctionExpressionDisplayText(GetType(), Token));
            if (HasBracket)
            {
                builder.Append(ExpressionBracketDisplayText.Left);
            }

            bool first = true;
            bool secondary = true;
            foreach (Expression child in Children)
            {
                if (first)
                {
                    // 跳过第一个
                    first = false;
                    continue;
                }

                if (secondary)
                {
                    secondary = false;
                }
                else
                {
                    builder.Append(ExpressionCommaDisplayText.Instance);
                }
                WriteChildDisplayText(child, builder, options);
            }
            if (HasBracket)
            {
                builder.Append(ExpressionBracketDisplayText.Right);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="child"></param>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected virtual void WriteChildDisplayText(Expression child, ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            child.WriteDisplayText(builder, options);
        }
    }
}