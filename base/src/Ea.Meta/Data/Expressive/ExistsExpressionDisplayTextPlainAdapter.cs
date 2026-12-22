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

using Ea.Expressive;
using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Expressive;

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
        Write(runningContext, resource, displayText, writer, ExpressionDisplayOptions.Default);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="resource"></param>
    /// <param name="displayText"></param>
    /// <param name="writer"></param>
    /// <param name="options"></param>
    protected override void Write(IRunningContext runningContext, ExpressionResource resource, ExistsExpressionDisplayText displayText, StringBuilder writer, ExpressionDisplayOptions options)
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
        writer.Append(expression.Condition?.GetDisplayPlain(runningContext, newResource, options));

        if (expression.IsNot is not TrueExpression && expression.IsNot is not FalseExpression)
        {
            writer.Append(Formatter.COMMA);
            // 
            writer.Append(expression.IsNot?.GetDisplayPlain(runningContext, newResource, options));
        }

        writer.Append(Formatter.RIGHT_BRACKET);
    }
}
