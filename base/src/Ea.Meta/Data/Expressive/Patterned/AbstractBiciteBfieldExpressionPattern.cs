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

using System;
using System.Collections.Generic;
using System.IO;
using Ea.Collections;
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBiciteBfieldExpressionPattern<TF> : AbstractCiteBfieldExpressionPattern<TF> where TF : AbstractBiciteBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof(AndExpression));
            types.Add(typeof(OrExpression));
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
            Expression leftVariable, leftValue, rightVariable, rightValue;
            return EntityBicite.ParseStandard(runningContext.Service<IEntityService>().Configurator,
                                                         resource, expression, out leftVariable, out leftValue, out rightVariable, out rightValue);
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
        protected override bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, TF bfield, out Expression template)
        {
            Expression idEq = new EqExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield.EntityBicite.LocalIdField), new CombExpression(Comb.Empty));
            Expression targetEq = new EqExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield.EntityBicite.LocalTargetField), new Int32Expression(0));
            template = new AndExpression(idEq, targetEq);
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
            if (EntityBicite.ParseStandard(runningContext.Service<IEntityService>().Configurator, resource, flattenedExpression.Expression,
                out Expression leftVariable, out Expression leftValue, out Expression rightVariable, out Expression rightValue))
            {
                VariableExpression variable = (VariableExpression)leftVariable;

                if (leftValue is CombExpression dataIdExpression && rightValue is Int32Expression entitySnExpression)
                {
                    Comb dataId = dataIdExpression.Value;
                    int entitySn = entitySnExpression.Value;
                    RelationalExpression relational = (RelationalExpression)flattenedExpression.Expression.Children[0];
                    EntityField entityField = variable.VariableName.GetField(runningContext, resource);
                    if (Inquiry.TryGetToken(runningContext, entitySn, dataId, out string token))
                    {
                        writer.Write(variable.GetDisplayPlain(runningContext, resource, options));
                        writer.Write(runningContext.GetString(relational.GetRelationalOperator()));
                        writer.Write(token);
                        return;
                    }
                }
                else if (leftValue is VariableExpression variable2)
                {
                    RelationalExpression relational = (RelationalExpression)flattenedExpression.Expression.Children[0];
                    writer.Write(variable.GetDisplayPlain(runningContext, resource, options));
                    writer.Write(runningContext.GetString(relational.GetRelationalOperator()));
                    writer.Write(variable2.GetDisplayPlain(runningContext, resource, options));
                    return;
                }
            }

            writer.Write(flattenedExpression.Expression.Children[0].GetDisplayPlain(runningContext, resource, options));
        }
    }
}