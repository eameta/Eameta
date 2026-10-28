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
    public sealed class RecordSumRelationalExpressionPattern: AbstractSpecialExpressionPattern
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof(LtExpression));
            types.Add(typeof(LeExpression));
            types.Add(typeof(GtExpression));
            types.Add(typeof(GeExpression));
            types.Add(typeof(EqExpression));
            types.Add(typeof(NeExpression));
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
            RelationalExpression relational = expression.As<RelationalExpression>();
            RecordSumExpression recordSum;
            Expression count;
            if (relational.Left is RecordSumExpression)
            {
                recordSum = (RecordSumExpression)relational.Left;
                count = relational.Right;
            }
            else if (relational.Right is RecordSumExpression)
            {
                recordSum = (RecordSumExpression)relational.Right;
                count = relational.Left;
            }
            else
            {
                return false;
            }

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
            Bentity targetBentity = runningContext.Service<IBentityService>().GetNumericAnyone(BentityType.Normal);
            if (targetBentity == null)
            {
                return null;
            }
            AbstractNumericBfield bfield = targetBentity.Fields.First(bf => bf is AbstractNumericBfield).As<AbstractNumericBfield>();
            return RelationalExpression.Create(RelationalOperator.Eq, new RecordSumExpression(targetBentity.EntityName, bfield.EntityFieldName, new TrueExpression()), new DecimalExpression(0m));
        }

        /// <summary>
        /// 创建供条件使用的表达式资源
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceExpressionResource"></param>
        /// <returns></returns>
        public static ExpressionResource CreateExpressionResource4Condition(IRunningContext runningContext, string targetEntityName, ExpressionResource sourceExpressionResource)
        {
            ExpressionResource expressionResource = new ExpressionResource(sourceExpressionResource);

            VariableExpressionResourceProvider variableExpressionResourceProvider = RecordSumExpression.CreateVariableExpressionResourceProvider(runningContext, targetEntityName, expressionResource);
            expressionResource.Providers.Add(variableExpressionResourceProvider);
            expressionResource.Queriables.Set(variableExpressionResourceProvider.VariableSourceGlobalName);

            return expressionResource;
        }
    }
}
