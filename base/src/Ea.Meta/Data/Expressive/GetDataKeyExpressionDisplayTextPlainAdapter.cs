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
sealed class GetDataKeyExpressionDisplayTextPlainAdapter: AbstractExpressionDisplayTextPlainAdapter<GetDataKeyExpressionDisplayText>
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="resource"></param>
    /// <param name="displayText"></param>
    /// <param name="writer"></param>
    protected override void Write(IRunningContext runningContext, ExpressionResource resource, GetDataKeyExpressionDisplayText displayText, StringBuilder writer)
    {
        GetDataKeyExpression expression = displayText.Expression;

        if (!(expression.SourcePrefix is ValueExpression
            && expression.JoinPrefix is ValueExpression
            && expression.CiteName is ValueExpression))
        {
            writer.Append(expression.ToString());
            return;
        }

        string sourcePrefix = (string)((ValueExpression)expression.SourcePrefix).ObjectValue;
        string joinPrefix = (string)((ValueExpression)expression.JoinPrefix).ObjectValue;
        string citeName = (string)((ValueExpression)expression.CiteName).ObjectValue;

        writer.Append(runningContext.Kernel.Resource.GetString(expression.GetType()));
        writer.Append(Formatter.LEFT_BRACKET);

        DataItemResource source = resource.Variables.Get(sourcePrefix);

        writer.Append(source.DisplayName.Get(runningContext) ?? source.GetAliasOrGlobalName(resource));

        Entity sourceEntity = source.GetSpec<Entity>();
        JoinSequence joinSequence = JoinSequence.Parse(runningContext, sourceEntity.Name, joinPrefix);

        writer.Append(Formatter.COMMA_SPACE);
        writer.Append(JoinSequenceUtil.GetDisplayName(runningContext,joinSequence));
        writer.Append(Formatter.COMMA_SPACE);

        if (!string.IsNullOrEmpty(citeName))
        {
            Entity endEntity = joinSequence.EndEntity;
            Bentity endBentity = runningContext.Service<IBentityService>().Get(endEntity.Name);
            if (endBentity.Fields.TryGetByEntityItem(citeName, out Bfield bfield))
            {
                writer.Append(bfield.DisplayName.Get(runningContext) ?? bfield.Name);
            }
            else
            {
                writer.Append(citeName);
            }
        }
         
        writer.Append(Formatter.RIGHT_BRACKET);
    }
}
