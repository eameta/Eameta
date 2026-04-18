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

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(int), Category = FunctionCategory.Data, ArgCount = 2)]
    public class RecordCountExpression: FunctionExpression, INewExpressionResource
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "RecordCount";

        /// <summary>
        /// 
        /// </summary>
        public RecordCountExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <param name="condition"></param>
        public RecordCountExpression(string targetEntityName, Expression condition) : base(new StringExpression(targetEntityName), condition)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Target
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Condition
        {
            get { return Children[1]; }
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
            return new RecordCountExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(TokenDisplayText).Append(ExpressionBracketDisplayText.Left);

            Target.WriteDisplayText(builder, options);
            builder.Append(ExpressionCommaDisplayText.Instance);
            builder.Append(new StringExpressionDisplayText(Condition.ToString()));
            builder.Append(ExpressionBracketDisplayText.Right);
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
            string targetEntityName = Target.Evaluate<string>(runningContext, expressionContext);

            ExpressionResource queryExpressionResource = new ExpressionResource(expressionContext.Resource);
            VariableExpressionResourceProvider variableExpressionResourceProvider = CreateVariableExpressionResourceProvider(runningContext, targetEntityName, queryExpressionResource);
            queryExpressionResource.Providers.Add(variableExpressionResourceProvider);
            queryExpressionResource.Queriables.Set(variableExpressionResourceProvider.VariableSourceGlobalName);

            ExpressionContext queryExpressionContext = new ExpressionContext(expressionContext, queryExpressionResource);

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(queryExpressionContext, false);

            if (Condition == null || Condition is FalseExpression)
            {
                return 0;
            }

            object result;
            if (Condition != null && Condition is TrueExpression)
            {
                result = criteria.ExecuteScalar(new CountExpression());
            }
            else
            {
                result = criteria.Add(Condition).ExecuteScalar(new CountExpression());
            }

            return result ?? 0;
        }

        /// <summary>
        /// 创建供条件使用的表达式资源
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceExpressionResource"></param>
        /// <returns></returns>
        internal static VariableExpressionResourceProvider CreateVariableExpressionResourceProvider(IRunningContext runningContext, string targetEntityName, ExpressionResource sourceExpressionResource)
        {
            Entity targetEntity = runningContext.Service<IEntityService>().Get(targetEntityName);

            VariableExpressionResourceProvider variableExpressionResourceProvider;
            int repeatTime = 0;
            do
            {
                // 确保不重名
                string key = repeatTime == 0 ? TOKEN : TOKEN + repeatTime;
                variableExpressionResourceProvider = new(Comb.Empty, key, targetEntity, string.Empty);
                repeatTime++;
            } while (sourceExpressionResource.Variables.Contains(variableExpressionResourceProvider.VariableSourceGlobalName));

            return variableExpressionResourceProvider;
        }
    }
}
