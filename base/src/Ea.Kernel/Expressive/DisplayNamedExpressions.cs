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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 具有显示名的表达式组
    /// </summary>
    public sealed class DisplayNamedExpressions
    {
        /// <summary>
        /// 
        /// </summary>
        public DisplayNamedExpressions()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        public DisplayNamedExpressions(Expression expression)
        {
            DisplayName = expression.ToString();
            Expressions = new Expression[] { expression };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="expression"></param>
        public DisplayNamedExpressions(string displayName, Expression expression)
        {
            DisplayName = displayName ?? expression.ToString();
            Expressions = new Expression[] { expression };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="expression1"></param>
        /// <param name="expression2"></param>
        public DisplayNamedExpressions(string displayName, Expression expression1, Expression expression2)
        {
            DisplayName = displayName?? expression1.ToString();
            Expressions = new Expression[] { expression1, expression2 };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="expressions"></param>
        public DisplayNamedExpressions(string displayName, params Expression[] expressions)
        {
            DisplayName = displayName;
            Expressions = expressions;
        }

        /// <summary>
        /// 显示名
        /// </summary>
        public string DisplayName
        {
            get;
            set;
        }

        /// <summary>
        /// 分组
        /// </summary>
        public string Group
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式
        /// </summary>
        public Expression[] Expressions
        {
            get;
            set;
        }
    }
}
