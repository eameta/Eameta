using System.Text;
using Ea.Data;
using Ea.Data.Expressive;

namespace Ea.Expressive
{
    /// <summary>
    /// 变量表达式显示文本工具类
    /// </summary>
    public static class VariableExpressionDisplayTextUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static string Get(IRunningContext runningContext, ExpressionResource expressionResource, Expression expression)
        {
            VariableExpression variableExpression = expression as VariableExpression;
            return variableExpression != null
                         ? InnerGet(runningContext, expressionResource, new VariableName(variableExpression.Name), "$")
                         : expression.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="variableNameString"></param>
        /// <returns></returns>
        public static string Get(IRunningContext runningContext, ExpressionResource expressionResource, string variableNameString)
        {
            return InnerGet(runningContext, expressionResource, new VariableName(variableNameString), null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public static string Get(IRunningContext runningContext, ExpressionResource expressionResource, VariableName variableName)
        {
            return InnerGet(runningContext, expressionResource, variableName, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="variableName"></param>
        /// <param name="prefix"></param>
        /// <returns></returns>
        private static string InnerGet(IRunningContext runningContext, ExpressionResource expressionResource, VariableName variableName, string prefix)
        {
            DataItemResource sourceResource = expressionResource.GetBySourcePrefix(variableName.SourcePrefix);

            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            EntityField field = EntityVariable.GetField(entityConfigurator, expressionResource, variableName);
            Bentity bentity = runningContext.Service<IBentityService>().Get(field.Parent.Name);

            StringBuilder builder = new StringBuilder();
            if (!string.IsNullOrEmpty(prefix))
            {
                builder.Append(prefix);
            }

            if (expressionResource.Queriables.Contains(sourceResource.GlobalName))
            {
                builder.Append("$");
            }

            // 数据源
            string sourcePrefixDisplayName = sourceResource.DisplayName.Get(runningContext) ?? sourceResource.Alias ?? sourceResource.GlobalName;
            builder.Append(sourcePrefixDisplayName);

            // 关系
            if (!string.IsNullOrEmpty(variableName.JoinPrefix))
            {
                JoinSequence joinSequence = JoinSequence.Parse(entityConfigurator, sourceResource.GetSpec<Entity>().Name, variableName.JoinPrefix);
                builder.Append("[").Append(JoinSequenceUtil.GetDisplayName(runningContext, joinSequence)).Append("]");
            }
            else
            {
                if (!string.IsNullOrEmpty(sourcePrefixDisplayName))
                {
                    builder.Append(":");
                }
            }

            // 字段
            Bfield bfield;
            if (bentity.Fields.TryGetByEntityItem(field.Name, out bfield))
            {
                builder.Append(bfield.DisplayName.Get(runningContext) ?? bfield.Name);
            }
            else
            {
                builder.Append(field.Name);
            }

            return builder.ToString();
        }
    }
}
