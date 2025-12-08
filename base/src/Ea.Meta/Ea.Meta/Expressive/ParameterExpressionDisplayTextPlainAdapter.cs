using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ParameterExpressionDisplayTextPlainAdapter: AbstractExpressionDisplayTextPlainAdapter<ParameterExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, ParameterExpressionDisplayText displayText, StringBuilder writer)
        {
            string displayName = resource.Parameters.Get(runningContext, displayText.Name).GetDisplayName(runningContext);
            writer.Append("@").Append(displayName ?? displayText.Name);
        }
    }
}
