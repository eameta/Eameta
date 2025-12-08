using System;
using System.Collections.Generic;
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class EnumBfieldExpressionPattern: AbstractFieldBfieldExpressionPattern<EnumBfield>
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
            RelationalExpression relationalExpression = expression as RelationalExpression;
            return relationalExpression != null && IsVariableMatch(runningContext, resource, relationalExpression.Left, relationalExpression.Right);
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
        protected override bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, EnumBfield bfield, out Expression template)
        {
            template = new EqExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield),
                                                 ValueExpression.Create((int)EnumUtil.GetValuesOrSingleValues(bfield.EnumType)[0]));
            return true;
        }
    }
}