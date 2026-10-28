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
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Data, ArgCount = 3)]
    public class ExistsExpression: FunctionExpression, INewExpressionResource
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Exists";

        /// <summary>
        /// 
        /// </summary>
        public ExistsExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <param name="condition"></param>
        /// <param name="isNot"></param>
        public ExistsExpression(string targetEntityName, Expression condition, bool isNot) : base(new StringExpression(targetEntityName), condition, isNot ? TrueExpression.Instance : FalseExpression.Instance)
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
        /// <returns></returns>
        public string GetTargetEntityName()
        {
            return Target.As<StringExpression>().Value;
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
        public Expression IsNot
        {
            get { return Children.Count == 3 ? Children[2] : FalseExpression.Instance; }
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
            return new ExistsExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new ExistsExpressionDisplayText(this));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parent"></param>
        /// <returns></returns>
        private ExpressionResource CreateExpressionResource4Condition(IRunningContext runningContext, ExpressionResource parent)
        {
            string targetEntityName = GetTargetEntityName();

            ExpressionResource expressionResource = new(parent);
            VariableExpressionResourceProvider variableExpressionResourceProvider = CreateVariableExpressionResourceProvider(runningContext, targetEntityName, parent);
            expressionResource.Providers.Add(variableExpressionResourceProvider);
            expressionResource.Queriables.Set(variableExpressionResourceProvider.VariableSourceGlobalName);

            return expressionResource;
        }

        #region 估值

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            ExpressionResource expressionResource = CreateExpressionResource4Condition(runningContext, expressionContext.Resource);

            bool isNot;
            if (IsNot is FalseExpression)
            {
                isNot = false;
            }
            else if (IsNot is TrueExpression)
            {
                isNot = true;
            }
            else
            {
                isNot = IsNot.Evaluate<bool>(runningContext, expressionContext);
            }

            ExpressionContext queryExpressionContext = new(expressionContext, expressionResource);

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(queryExpressionContext, false);

            if (isNot)
            {
                if (Condition == null || Condition is FalseExpression)
                {
                    return true;
                }

                if (Condition != null && Condition is TrueExpression)
                {
                    return !criteria.Exists();
                }

                return !criteria.Add(Condition).Exists();
            }
            else
            {
                if (Condition == null || Condition is FalseExpression)
                {
                    return false;
                }

                if (Condition != null && Condition is TrueExpression)
                {
                    return criteria.Exists();
                }

                return criteria.Add(Condition).Exists();
            }
        }

        #endregion

        #region 高级轮询

        /// <summary>
        /// 高级轮询
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        protected override bool RecurseImpl(IRunningContext runningContext, ExpressionResource expressionResource, Func<IRunningContext, ExpressionResource, Expression, bool> handler)
        {
            bool result = handler(runningContext, expressionResource, this);
            if (!result)
            {
                return false;
            }

            result = Target.Recurse(runningContext, expressionResource, handler);
            if (!result)
            {
                return false;
            }

            // 转换表达式资源
            ExpressionResource conditionExpressionResource = CreateExpressionResource4Condition(runningContext, expressionResource);
            result = Condition.Recurse(runningContext, conditionExpressionResource, handler);
            if (!result)
            {
                return false;
            }

            return IsNot.Recurse(runningContext, expressionResource, handler);
        }

        #endregion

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
                variableExpressionResourceProvider = new(Comb.Empty, repeatTime == 0 ? ExistsExpression.TOKEN : ExistsExpression.TOKEN + repeatTime, targetEntity, string.Empty);
                repeatTime++;
            } while (sourceExpressionResource.Variables.Contains(variableExpressionResourceProvider.VariableSourceGlobalName));

            return variableExpressionResourceProvider;
        }
    }
}
