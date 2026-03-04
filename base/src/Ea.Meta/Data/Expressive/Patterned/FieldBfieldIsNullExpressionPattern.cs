
using Ea.Expressive;
using System;
using System.Collections.Generic;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class FieldBfieldIsNullExpressionPattern : AbstractFieldBfieldExpressionPattern<AbstractFieldBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof(IsNullExpression));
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
            if (expression is IsNullExpression isNullExpression)
            {
                if (isNullExpression.Argument is VariableExpression variableExpression)
                {
                    return IsMatch(runningContext, resource, variableExpression.VariableName);
                }
            }
            return false;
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
        protected override bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, AbstractFieldBfield bfield, out Expression template)
        {
            template = new IsNullExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield));
            return true;
        }
    }
}
