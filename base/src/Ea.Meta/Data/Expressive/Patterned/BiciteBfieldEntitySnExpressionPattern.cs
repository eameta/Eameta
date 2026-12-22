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
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.Data.Expressive.Patterned;

/// <summary>
/// 
/// </summary>
public sealed class BiciteBfieldEntitySnExpressionPattern : AbstractCiteBfieldExpressionPattern<AbstractBiciteBfield>
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="types"></param>
    protected override void AddSupportTypes(List<Type> types)
    {
        types.Add(typeof(EqExpression));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="resource"></param>
    /// <param name="expression"></param>
    /// <returns></returns>
    protected override bool IsMatch(IRunningContext runningContext, ExpressionResource resource, Expression expression)
    {
        return EntityBicite.ParseEntitySnStandard(runningContext.Service<IEntityService>().Configurator, resource, expression, out _, out _);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="resource"></param>
    /// <param name="sourcePrefix"></param>
    /// <param name="joinPrefix"></param>
    /// <param name="bfield"></param>
    /// <param name="template"></param>
    /// <returns></returns>
    protected override bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, AbstractBiciteBfield bfield, out Expression template)
    {
        template = new EqExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield.EntityBicite.LocalTargetField), new Int32Expression(0));
        return true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="resource"></param>
    /// <param name="flattenedExpression"></param>
    /// <param name="writer"></param>
    protected override void WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, TextWriter writer)
    {
        WriteDisplay(runningContext, resource, flattenedExpression, writer, ExpressionDisplayOptions.Default);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="resource"></param>
    /// <param name="flattenedExpression"></param>
    /// <param name="writer"></param>
    /// <param name="options"></param>
    protected override void WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, TextWriter writer, ExpressionDisplayOptions options)
    {
        if (EntityBicite.ParseEntitySnStandard(runningContext.Service<IEntityService>().Configurator, resource, flattenedExpression.Expression,
            out Expression variable1, out Expression value))
        {
            VariableExpression variable = (VariableExpression)variable1;

            if (value is Int32Expression entitySnExpression)
            {
                int entitySn = entitySnExpression.Value;
                EntityField entityField = variable.VariableName.GetField(runningContext, resource);
                writer.Write(variable.GetDisplayPlain(runningContext, resource, options));
                RelationalExpression relational = (RelationalExpression)flattenedExpression.Expression;
                writer.Write(runningContext.GetString(relational.GetRelationalOperator()));
                if (runningContext.Service<IEntityService>().Configurator.TryGet(entitySn, out Entity entity))
                {
                    writer.Write(runningContext.Service<IBentityService>().Get(entitySn).DisplayName.Get(runningContext));
                }
                else
                {
                    writer.Write($"{entitySn}");
                }
                return;
            }
        }

        writer.Write(flattenedExpression.Expression.GetDisplayPlain(runningContext, resource, options));
    }
}
