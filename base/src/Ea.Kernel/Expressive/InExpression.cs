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
using Ea.Expressive;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Usual, ArgCount = -2)]
    public sealed class InExpression : InfixExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "in";

        /// <summary>
        /// 
        /// </summary>
        public InExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="items"></param>
        public InExpression(Expression target, params Expression[] items)
            : base(target, items)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="items"></param>
        public InExpression(Expression target, params int[] items)
            : base(target, ValueExpression.CreateAll(items))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="items"></param>
        public InExpression(Expression target, params Comb[] items)
            : base(target, ValueExpression.CreateAll(items))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="items"></param>
        public InExpression(Expression target, IEnumerable<Comb> items)
            : base(target, ValueExpression.CreateAll(items))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="items"></param>
        public InExpression(Expression target, params string[] items)
            : base(target, ValueExpression.CreateAll(items))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="items"></param>
        public InExpression(Expression target, IEnumerable<string> items)
            : base(target, ValueExpression.CreateAll(items))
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
        public int[] GetInt32Args()
        {
            Expression[] rights = GetRights();
            int[] results = new int[rights.Length];
            for (int i = 0; i < rights.Length; i++)
            {
                results[i] = rights[i].As<Int32Expression>().Value;
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string[] GetStringArgs()
        {
            Expression[] rights = GetRights();
            string[] results = new string[rights.Length];
            for (int i = 0; i < rights.Length; i++)
            {
                results[i] = rights[i].As<StringExpression>().Value;
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new InExpression();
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
            object targetValue = Left.Evaluate<object>(runningContext, expressionContext);
            bool first = true;
            foreach (Expression child in Children)
            {
                if (first)
                {
                    // 跳过第一个
                    first = false;
                    continue;
                }
                object itemValue = child.Evaluate<object>(runningContext, expressionContext);
                if (Equals(targetValue, itemValue))
                {
                    return true;
                }
            }
            return false;
        }
    }
}