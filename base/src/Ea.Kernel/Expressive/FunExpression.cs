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
    /// 自定义函数，动态编译，第一个参数为函数名简名或函数唯一Id
    /// </summary>
    [FunctionExpression(TOKEN, Category = FunctionCategory.Other, ArgCount = -2)]
    public sealed class FunExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Fun";

        /// <summary>
        /// 
        /// </summary>
        public FunExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        public FunExpression(params Expression[] args) : base(args)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression FunName
        {
            get { return Children[0]; }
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
            return new FunExpression();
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
            string funAliasOrId = FunName.Evaluate<string>(runningContext, expressionContext);
            CustomFun fun;
            if (Plain.TryDeserialize(funAliasOrId, out Comb funId))
            {
                fun = runningContext.Service<ICustomFunService>().Get(funId);
            }
            else
            {
                fun = runningContext.Service<ICustomFunService>().Get(funAliasOrId);
            }

            object[] args = new object[Children.Count - 1];
            for (int i = 0; i < args.Length; i++)
            {
                args[i] = Children[i + 1].Evaluate<object>(runningContext, expressionContext);
            }

            return fun.Invoke(runningContext, args);
        }
    }
}
