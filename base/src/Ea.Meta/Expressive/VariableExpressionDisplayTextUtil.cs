// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
        /// <param name="options">显示选项，空引用时按默认选项处理</param>
        /// <returns></returns>
        public static string Get(IRunningContext runningContext, ExpressionResource expressionResource, Expression expression, ExpressionDisplayOptions options = null)
        {
            VariableExpression variableExpression = expression as VariableExpression;
            return variableExpression != null
                         ? InnerGet(runningContext, expressionResource, new VariableName(variableExpression.Name), "$", options)
                         : expression.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="variableNameString"></param>
        /// <param name="options">显示选项，空引用时按默认选项处理</param>
        /// <returns></returns>
        public static string Get(IRunningContext runningContext, ExpressionResource expressionResource, string variableNameString, ExpressionDisplayOptions options = null)
        {
            return InnerGet(runningContext, expressionResource, new VariableName(variableNameString), null, options);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="variableName"></param>
        /// <param name="options">显示选项，空引用时按默认选项处理</param>
        /// <returns></returns>
        public static string Get(IRunningContext runningContext, ExpressionResource expressionResource, VariableName variableName, ExpressionDisplayOptions options = null)
        {
            return InnerGet(runningContext, expressionResource, variableName, null, options);
        }

        /// <summary>
        /// 是否隐藏数据源的名称
        /// </summary>
        /// <param name="expressionResource">表达式资源（用于判断空别名是否有效归属）</param>
        /// <param name="sourceResource">数据源</param>
        /// <param name="options">显示选项</param>
        /// <remarks>
        /// 别名为空（设计器中显示为“空(默认)”）且该空别名未被更高优先级数据源占用时，
        /// 表示该数据源是当前主要数据，友好文本可以省略数据源名。
        /// </remarks>
        /// <returns></returns>
        internal static bool IsSourceNameHidden(ExpressionResource expressionResource, DataItemResource sourceResource, ExpressionDisplayOptions options)
        {
            options ??= ExpressionDisplayOptions.Default;
            return options.HideEmptyAliasSourceName
                   && sourceResource != null
                   && sourceResource.HasAlias
                   && sourceResource.Alias.Length == 0
                   && expressionResource != null
                   && expressionResource.GetAvailableAlias(sourceResource) != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="variableName"></param>
        /// <param name="prefix"></param>
        /// <param name="options">显示选项，空引用时按默认选项处理</param>
        /// <returns></returns>
        private static string InnerGet(IRunningContext runningContext, ExpressionResource expressionResource, VariableName variableName, string prefix, ExpressionDisplayOptions options)
        {
            options ??= ExpressionDisplayOptions.Default;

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

            // 数据源（别名为空即“空(默认)”，表示当前主要数据，可按显示选项省略数据源名）
            string sourcePrefixDisplayName = sourceResource.DisplayName.Get(runningContext) ?? sourceResource.Alias ?? sourceResource.GlobalName;
            if (IsSourceNameHidden(expressionResource, sourceResource, options))
            {
                sourcePrefixDisplayName = null;
            }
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
