using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public static class ParameterExpressionDisplayTextUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static string Get(IRunningContext runningContext, ExpressionResource expressionResource, ParameterExpression expression)
        {
            string displayName = expressionResource.Parameters.Get(runningContext, expression.Name).GetDisplayName(runningContext);
            return (displayName ?? expression.Name);
        }
    }
}
