using Ea.Authorization;
using Ea.Expressive;
using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Operational
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CheckOperationExpressionDisplayTextPlainAdapter : AbstractExpressionDisplayTextPlainAdapter<CheckOperationExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, CheckOperationExpressionDisplayText displayText, StringBuilder writer)
        {
            CheckOperationExpression expression = displayText.Expression;

            Type type = expression.GetType();
            writer.Append(runningContext.Kernel.Resource.GetString(type) ?? type.Name);
            writer.Append(Formatter.LEFT_BRACKET);

            Comb currentOperationId = expression.OperationId.As<CombExpression>().Value;
            if (runningContext.Service<IOperationService>().TryGet(currentOperationId, out Operation currentOperation))
            {
                writer.Append(currentOperation.FullDisplayName.Get(runningContext));
            }
            else
            {
                writer.Append(currentOperationId);
            }

            writer.Append(Formatter.RIGHT_BRACKET);
        }
    }
}
