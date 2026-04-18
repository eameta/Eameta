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

using Ea.Authorization;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Operational
{
    /// <summary>
    /// 检查模块权限
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Purview, ArgCount = 1)]
    public class CheckOperationExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "CheckOperation";

        /// <summary>
        /// 
        /// </summary>
        public CheckOperationExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operationId"></param>
        public CheckOperationExpression(Expression operationId) : base(operationId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression OperationId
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
            return new CheckOperationExpression();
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
            Comb operationId = OperationId.Evaluate<Comb>(runningContext, expressionContext);
            Operation operation;
            if (runningContext.Service<IOperationService>().TryGet(operationId, out operation))
            {
                return operation.Check(runningContext, Principal.Current, true);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new CheckOperationExpressionDisplayText(this));
        }
    }
}

