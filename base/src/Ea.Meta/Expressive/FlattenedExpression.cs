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
    /// 扁平化后的表达式包装类
    /// </summary>
    public sealed class FlattenedExpression
    {
        /// <summary>
        /// 扁平化后的表达式包装类
        /// </summary>
        /// <param name="expression"></param>
        internal FlattenedExpression(Expression expression)
        {
            Expression = expression;
        }

        /// <summary>
        /// 扁平化后的表达式包装类
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="pattern"></param>
        internal FlattenedExpression(Expression expression, IExpressionPattern pattern): this(expression)
        {
            Pattern = pattern;
        }

        /// <summary>
        /// 表达式
        /// </summary>
        public Expression Expression
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public IExpressionPattern Pattern
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Expression.ToString();
        }
    }
}
