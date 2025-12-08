using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DecimalExpressionDisplayTextPlainAdapter: AbstractExpressionDisplayTextPlainAdapter<DecimalExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, DecimalExpressionDisplayText displayText, StringBuilder writer)
        {
            writer.Append(displayText.Value);
        }
    }
}
