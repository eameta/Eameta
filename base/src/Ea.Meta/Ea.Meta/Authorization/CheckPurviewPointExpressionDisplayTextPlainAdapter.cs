using Ea.Authorization;
using Ea.Expressive;
using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CheckPurviewPointExpressionDisplayTextPlainAdapter : AbstractExpressionDisplayTextPlainAdapter<CheckPurviewPointExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, CheckPurviewPointExpressionDisplayText displayText, StringBuilder writer)
        {
            CheckPurviewPointExpression expression = displayText.Expression;

            Type type = expression.GetType();
            writer.Append(runningContext.Kernel.Resource.GetString(type) ?? type.Name);
            writer.Append(Formatter.LEFT_BRACKET);

            Comb currentPurviewPointId = expression.PurviewPointId.As<CombExpression>().Value;
            if (runningContext.Service<IPurviewPointService>().TryGet(currentPurviewPointId, out PurviewPoint currentPurviewPoint))
            {
                writer.Append(currentPurviewPoint.GetDesigningDisplayName(runningContext));
            }
            else if (runningContext.Service<IModuleService>().TryGet(currentPurviewPointId, out Module module))
            {
                writer.Append(module.DisplayName.Get(runningContext));
            }
            else
            {
                writer.Append(currentPurviewPointId);
            }

            writer.Append(Formatter.RIGHT_BRACKET);
        }
    }
}
