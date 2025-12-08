using Ea.Expressive;
using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ExistsExpressionDisplayTextPlainAdapter: AbstractExpressionDisplayTextPlainAdapter<ExistsExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, ExistsExpressionDisplayText displayText, StringBuilder writer)
        {
            ExistsExpression expression = displayText.Expression;

            if (expression.IsNot is TrueExpression)
            {
                writer.Append(Resources.TypeRes_Ea_Data_Expressive_ExistsExpression_IsNot_true);
            }
            else if (expression.IsNot is FalseExpression)
            {
                writer.Append(Resources.TypeRes_Ea_Data_Expressive_ExistsExpression_IsNot_false);
            }
            else
            {
                Type type = expression.GetType();
                writer.Append(runningContext.Kernel.Resource.GetString(type) ?? type.Name);
            }

            writer.Append(Formatter.LEFT_BRACKET);

            string targetEntityName = ((StringExpression)expression.Target).Value;
            Bentity targetBentity = runningContext.Service<IBentityService>().Get(targetEntityName);
            writer.Append(targetBentity.DisplayName.Get(runningContext) ?? targetBentity.EntityName);

            writer.Append(Formatter.COMMA);
            
            // 条件
            ExpressionResource newResource = new ExpressionResource(resource);
            VariableExpressionResourceProvider variableExpressionResourceProvider = ExistsExpression.CreateVariableExpressionResourceProvider(runningContext, targetEntityName, resource);
            newResource.Providers.Add(variableExpressionResourceProvider);
            newResource.Queriables.Set(variableExpressionResourceProvider.VariableSourceGlobalName);
            writer.Append(expression.Condition?.GetDisplayPlain(runningContext, newResource));

            if (expression.IsNot is not TrueExpression && expression.IsNot is not FalseExpression)
            {
                writer.Append(Formatter.COMMA);
                // 
                writer.Append(expression.IsNot?.GetDisplayPlain(runningContext, newResource));
            }

            writer.Append(Formatter.RIGHT_BRACKET);
        }
    }
}
