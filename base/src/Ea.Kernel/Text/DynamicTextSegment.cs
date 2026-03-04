using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class DynamicTextSegment
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="writer"></param>
        internal void InternalEvaluate(IRunningContext runningContext, ExpressionContext expressionContext, StreamWriter writer)
        {
            Evaluate(runningContext, expressionContext, writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="writer"></param>
        protected abstract void Evaluate(IRunningContext runningContext, ExpressionContext expressionContext, StreamWriter writer);
    }
}
