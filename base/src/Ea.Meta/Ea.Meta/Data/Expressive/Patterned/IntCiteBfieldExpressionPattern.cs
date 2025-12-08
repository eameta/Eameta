using System;
using System.Collections.Generic;
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class IntCiteBfieldExpressionPattern : AbstractCiteBfieldExpressionPattern<IntCiteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof(EqExpression));
            types.Add(typeof(NeExpression));
            types.Add(typeof(InExpression));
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
            if (expression is RelationalExpression relational)
            {
                return relational != null && IsVariableMatch(runningContext, resource, relational.Left, relational.Right);
            }
            else if (expression is InExpression inExpression)
            {
                return IsVariableMatch(runningContext, resource, inExpression.Left) && IsAllIntValue(inExpression);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inExpression"></param>
        /// <returns></returns>
        private static bool IsAllIntValue(InExpression inExpression)
        {
            bool first = true;
            foreach(Expression child in inExpression.Children)
            {
                if (first)
                {
                    first = false;
                    continue;
                }
                if (!(child is Int32Expression))
                {
                    return false;
                }
            }
            return true;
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
        protected override bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, IntCiteBfield bfield, out Expression template)
        {
            template = new EqExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield.EntityIntCite.LocalIdField), new Int32Expression(0));
            return true;
        }
    }
}