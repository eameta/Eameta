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
    /// 这个好像没有什么用
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Other, ArgCount = -1)]
    public sealed class AndIfExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "AndIf";

        /// <summary>
        /// 
        /// </summary>
        public AndIfExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        public AndIfExpression(params Expression[] args) : base(args)
        {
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
            return new AndIfExpression();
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
            if (Children.Count == 0)
            {
                // 无条件为真，即没有一个条件不符合
                return true;
            }

            foreach (Expression child in Children)
            {
                if (child is CaseExpression _case)
                {
                    // 条件分支，符合条件则采用
                    if (_case.Condition.Evaluate<bool>(runningContext, expressionContext))
                    {
                        if (!_case.Expression.Evaluate<bool>(runningContext, expressionContext))
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    // 无条件分支，建议放在最后
                    if (!child.Evaluate<bool>(runningContext, expressionContext))
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
