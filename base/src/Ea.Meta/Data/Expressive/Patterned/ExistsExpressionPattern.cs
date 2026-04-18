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

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExistsExpressionPattern: AbstractSpecialExpressionPattern
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof(ExistsExpression));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool IsMatch(IRunningContext runningContext, ExpressionResource resource, Expression expression)
        {
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        protected override Expression CreateStandard(IRunningContext runningContext, ExpressionResource expressionResource)
        {
            Bentity targetBentity = runningContext.Service<IBentityService>().GetAnyone(BentityType.Normal);
            if (targetBentity == null)
            {
                return null;
            }
            return new ExistsExpression(targetBentity.EntityName, new TrueExpression(), false);
        }

        /// <summary>
        /// 创建供条件使用的表达式资源
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceExpressionResource"></param>
        /// <returns></returns>
        public static ExpressionResource CreateExpressionResource4Condition(IRunningContext runningContext, string targetEntityName, ExpressionResource sourceExpressionResource)
        {
            ExpressionResource expressionResource = new(sourceExpressionResource);

            VariableExpressionResourceProvider variableExpressionResourceProvider = ExistsExpression.CreateVariableExpressionResourceProvider(runningContext, targetEntityName, expressionResource);
            expressionResource.Providers.Add(variableExpressionResourceProvider);
            expressionResource.Queriables.Set(variableExpressionResourceProvider.VariableSourceGlobalName);

            return expressionResource;
        }
    }
}
