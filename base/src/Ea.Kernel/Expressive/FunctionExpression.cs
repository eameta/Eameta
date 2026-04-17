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
    /// 函数基类
    /// </summary>
    public abstract class FunctionExpression : Expression
    {
        private ExpressionDisplayText tokenDisplayText;

        /// <summary>
        /// 
        /// </summary>
        protected FunctionExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        protected FunctionExpression(params Expression[] children)
            : base(children)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected abstract string Token { get; }

        /// <summary>
        /// 
        /// </summary>
        protected ExpressionDisplayText TokenDisplayText
        {
            get { return tokenDisplayText ??= new FunctionExpressionDisplayText(GetType(), Token); }
        }

        /// <summary>
        /// 
        /// </summary>
        internal override sealed OperatorPriority Priority
        {
            get { return OperatorPriority.First; }
        }

        /// <summary>
        /// 
        /// </summary>
        public FunctionInfo Info
        {
            get;
            internal set; 
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        protected override sealed void OnCreatedExpression(Expression expression)
        {
            base.OnCreatedExpression(expression);
            ((FunctionExpression)expression).Info = Info;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_parent"></param>
        /// <param name="_children"></param>
        protected override sealed void InitializeCheckParentAndChildren(Expression _parent, IList<Expression> _children)
        {
            base.InitializeCheckParentAndChildren(_parent, _children);

            if (Info == null)
            {
                // 直接新增的函数没有Info，所以跳过验证。
                // 这种情况也不需要验证参数，因为都是直接调用方法，不会有参数数量不对的问题
                return;
            }

            // 无限参数
            bool unlimited = false;
            // 固定参数数量
            int fixedArgCount = 0;
            if (Info.ArgCount < 0)
            {
                // 负值表示无限参数，负值具体大小表示其中固定参数数量
                fixedArgCount = Math.Abs(Info.ArgCount + 1);
                unlimited = true;
            }
            else
            {
                fixedArgCount = Info.ArgCount;
            }

            // 实际参数
            int actualCount = _children == null ? 0 : _children.Count;

            if (unlimited)
            {
                // 无限参数
                if (actualCount < fixedArgCount)
                {
                    throw new ExpressiveParseException($"解析{Token}函数时发生错误，期待子表达式数为{fixedArgCount}，实际子表达式数为{actualCount}。");
                }
            }
            else
            {
                if (Info.ArgOptional <= 0)
                {
                    // 固定参数数量
                    if (fixedArgCount != actualCount)
                    {
                        throw new ExpressiveParseException($"解析{Token}函数时发生错误，期待子表达式数为{fixedArgCount}，实际子表达式数为{actualCount}。");
                    }
                }
                else
                {
                    // 固定参数 + 可选参数
                    if (fixedArgCount != actualCount || (fixedArgCount + Info.ArgOptional) != actualCount)
                    {
                        throw new ExpressiveParseException($"解析{Token}函数时发生错误，期待子表达式数为{fixedArgCount}或{fixedArgCount + Info.ArgOptional}，实际子表达式数为{actualCount}。");
                    }
                }

            }
        }

        /// <summary>
        /// 初始化时检查上级和子级
        /// </summary>
        /// <param name="_parent"></param>
        /// <param name="_children"></param>
        /// <param name="expectChildCount">期望的子表达式数量</param>
        protected void InitializeCheckParentAndChildren(Expression _parent, IList<Expression> _children, int expectChildCount)
        {
            if (expectChildCount <= 0)
            {
                if (_children != null && _children.Count > 0)
                {
                    throw new ExpressiveParseException($"解析{Token}函数时发生错误，期待的子表达式数为{expectChildCount}，实际的数量为{(_children.Count)}。");
                }
            }
            else
            {
                if (_children == null || _children.Count != expectChildCount)
                {
                    throw new ExpressiveParseException($"解析{Token}函数时发生错误，期待的子表达式数为{expectChildCount}，实际的数量为{(_children.Count)}。");
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void InnerSerialize(StringBuilder builder)
        {
            builder.Append(Token).Append(Formatter.LEFT_BRACKET_CHAR);
            bool first = true;
            foreach (Expression child in Children)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(Formatter.COMMA_SPACE);
                }
                child.Serialize(builder);
            }
            builder.Append(Formatter.RIGHT_BRACKET_CHAR);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(TokenDisplayText).Append(ExpressionBracketDisplayText.Left);

            bool first = true;
            foreach (Expression child in Children)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(ExpressionCommaDisplayText.Instance);
                }
                child.WriteDisplayText(builder, options);
            }
            builder.Append(ExpressionBracketDisplayText.Right);
        }
    }
}