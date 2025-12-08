using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class StringExpressionDisplayTextPlainAdapter: AbstractExpressionDisplayTextPlainAdapter<StringExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, StringExpressionDisplayText displayText, StringBuilder writer)
        {
            writer.Append(string.IsNullOrEmpty(displayText.Value) ? runningContext.Kernel.Resource.GetString(UsualText.Empty) : Formatter.EscapeDoubleQuotationMark(displayText.Value));
        }
    }
}
