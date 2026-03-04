using System;
using System.Collections.Generic;
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BooleanBfieldExpressionPattern: AbstractFieldBfieldExpressionPattern<BooleanBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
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
            EqExpression eq = expression as EqExpression;
            if (eq != null)
            {
                return IsVariableMatch(runningContext, resource, eq.Left, eq.Right);
            }

            NeExpression ne = (NeExpression)expression;
            return IsVariableMatch(runningContext, resource, ne.Left, ne.Right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <param name="template"></param>
        /// <returns></returns>
        protected override bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, BooleanBfield bfield, out Expression template)
        {
            template = new EqExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield),
                                                 (bool) bfield.EntityField.InitialObjectValue ? (Expression) TrueExpression.Instance : FalseExpression.Instance);
            return true;
        }
    }
}
