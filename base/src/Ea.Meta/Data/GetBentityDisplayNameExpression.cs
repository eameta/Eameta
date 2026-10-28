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

namespace Ea.Data
{
    /// <summary>
    /// 获取表显示名
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Other, ArgCount = 1)]
    public sealed class GetBentityDisplayNameExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "GetBentityDisplayName";

        /// <summary>
        /// 
        /// </summary>
        public GetBentityDisplayNameExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameOrSn"></param>
        public GetBentityDisplayNameExpression(Expression nameOrSn) : base(nameOrSn)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression NameOrSn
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
            return new GetBentityDisplayNameExpression();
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
            object nameOrSn = NameOrSn.Evaluate(runningContext, expressionContext, typeof(object));
            if (nameOrSn is string name)
            {
                return runningContext.Service<IBentityService>().Get(name).DisplayName.Get(runningContext);
            }
            else
            {
                int sn = (int)nameOrSn;
                return runningContext.Service<IBentityService>().Get(sn).DisplayName.Get(runningContext);
            }
        }
    }
}
