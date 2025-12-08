using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class RelationalExpressionOperatorDisplayTextPlainAdapter: AbstractExpressionDisplayTextPlainAdapter<RelationalExpressionOperatorDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, RelationalExpressionOperatorDisplayText displayText, StringBuilder writer)
        {
            writer.Append(runningContext.Kernel.Resource.GetString(displayText.Operator) ?? displayText.Operator.ToString());
        }
    }
}
