using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class VariableExpressionDisplayTextPlainAdapter : AbstractExpressionDisplayTextPlainAdapter<VariableExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, VariableExpressionDisplayText displayText, StringBuilder writer)
        {
            writer.Append("$").Append(VariableExpressionDisplayTextUtil.Get(runningContext, resource, displayText.Name));
        }
    }
}
