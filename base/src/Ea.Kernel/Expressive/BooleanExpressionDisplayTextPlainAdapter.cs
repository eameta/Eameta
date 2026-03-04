using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BooleanExpressionDisplayTextPlainAdapter: AbstractExpressionDisplayTextPlainAdapter<BooleanExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, BooleanExpressionDisplayText displayText, StringBuilder writer)
        {
            writer.Append(runningContext.Kernel.Resource.GetString(displayText.Value ? UsualText.True : UsualText.False));
        }
    }
}
