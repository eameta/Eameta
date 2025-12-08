using System;
using System.Collections.Generic;
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractInt64BfieldExpressionPattern<TF> : AbstractNumericBfieldExpressionPattern<TF> where TF : AbstractInt64Bfield
    {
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
            template = new GtExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield), new Int64Expression(0L));
            return true;
        }
    }
}
