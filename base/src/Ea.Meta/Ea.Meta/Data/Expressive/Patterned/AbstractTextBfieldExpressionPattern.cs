using System;
using System.Collections.Generic;
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractTextBfieldExpressionPattern<TF> : AbstractFieldBfieldExpressionPattern<TF> where TF : AbstractTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof (LikeExpression));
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
            if (expression is EqExpression || expression is NeExpression)
            {
                RelationalExpression relationalExpression = (RelationalExpression)expression;
                return IsVariableMatch(runningContext, resource, relationalExpression.Left, relationalExpression.Right);
            }

            LikeExpression likeExpression = expression as LikeExpression;
            return likeExpression != null && IsVariableMatch(runningContext, resource, likeExpression.Left);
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
        protected override bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, TF bfield, out Expression template)
        {
            template = new EqExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield), new StringExpression(string.Empty));
            return true;
        }
    }
}