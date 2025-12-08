using System;
using System.Collections.Generic;
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractNumericBfieldExpressionPattern<TF> : AbstractFieldBfieldExpressionPattern<TF> where TF : AbstractNumericBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof (LtExpression));
            types.Add(typeof (LeExpression));
            types.Add(typeof (GtExpression));
            types.Add(typeof (GeExpression));
            types.Add(typeof (EqExpression));
            types.Add(typeof (NeExpression));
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
            RelationalExpression relationalExpression = expression as RelationalExpression;
            return relationalExpression != null && IsVariableMatch(runningContext, resource, relationalExpression.Left, relationalExpression.Right);
        }
    }
}