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
    public sealed class RecordCountRelationalExpressionPattern: AbstractSpecialExpressionPattern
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
            RecordCountExpression recordCount;
            Expression count;
            if (relational.Left is RecordCountExpression)
            {
                recordCount = (RecordCountExpression)relational.Left;
                count = relational.Right;
            }
            else if (relational.Right is RecordCountExpression)
            {
                recordCount = (RecordCountExpression)relational.Right;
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
            Bentity targetBentity = runningContext.Service<IBentityService>().GetAnyone(BentityType.Normal);
            if (targetBentity == null)
            {
                return null;
            }
            return RelationalExpression.Create(RelationalOperator.Eq, new RecordCountExpression(targetBentity.EntityName, new TrueExpression()), new Int32Expression(0));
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

            VariableExpressionResourceProvider variableExpressionResourceProvider = RecordCountExpression.CreateVariableExpressionResourceProvider(runningContext, targetEntityName, expressionResource);
            expressionResource.Providers.Add(variableExpressionResourceProvider);
            expressionResource.Queriables.Set(variableExpressionResourceProvider.VariableSourceGlobalName);

            return expressionResource;
        }
    }
}
