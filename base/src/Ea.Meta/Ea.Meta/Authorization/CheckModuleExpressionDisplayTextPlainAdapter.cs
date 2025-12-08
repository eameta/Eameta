using Ea.Expressive;
using Ea.Operational;
using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CheckModuleExpressionDisplayTextPlainAdapter : AbstractExpressionDisplayTextPlainAdapter<CheckModuleExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, CheckModuleExpressionDisplayText displayText, StringBuilder writer)
        {
            CheckModuleExpression expression = displayText.Expression;

            Type type = expression.GetType();
            writer.Append(runningContext.Kernel.Resource.GetString(type) ?? type.Name);
            writer.Append(Formatter.LEFT_BRACKET);

            Comb currentModuleId = expression.ModuleId.As<CombExpression>().Value;
            if (runningContext.Service<IModuleService>().TryGet(currentModuleId, out Module currentModule))
            {
                writer.Append(currentModule.DisplayName.Get(runningContext));
            }
            else
            {
                writer.Append(currentModuleId);
            }

            writer.Append(Formatter.RIGHT_BRACKET);
        }
    }
}
