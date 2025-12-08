using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CombExpressionDisplayTextPlainAdapter : AbstractExpressionDisplayTextPlainAdapter<CombExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, CombExpressionDisplayText displayText, StringBuilder writer)
        {
            if (displayText.Value == Comb.Empty)
            {
                writer.Append("空");
            }
            else
            {
                writer.Append(Plain.Serialize(displayText.Value));
            }
        }
    }
}
