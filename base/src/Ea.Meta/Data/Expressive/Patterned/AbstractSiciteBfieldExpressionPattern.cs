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
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractSiciteBfieldExpressionPattern<TF> : AbstractCiteBfieldExpressionPattern<TF> where TF : AbstractSiciteBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof(EqExpression));
            types.Add(typeof(NeExpression));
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
            RelationalExpression relationalExpression = expression as RelationalExpression;
            return relationalExpression != null && IsVariableMatch(runningContext, resource, relationalExpression.Left, relationalExpression.Right);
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
            template = new EqExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield.EntitySicite.LocalIdField), new CombExpression(Comb.Empty));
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
            RelationalExpression relational = (RelationalExpression)flattenedExpression.Expression;
            VariableExpression variable;
            Expression value;
            if (relational.Left is VariableExpression)
            {
                variable = (VariableExpression)relational.Left;
                value = relational.Right;
            }
            else
            {
                variable = (VariableExpression)relational.Right;
                value = relational.Left;
            }

            if (value is CombExpression combValue && !combValue.IsEmpty)
            {
                EntityField entityField = variable.VariableName.GetField(runningContext, resource);
                if (entityField.Parent.Sicites.TryFindByField(entityField.Name, out EntitySicite entitySicite))
                {
                    if (Inquiry.TryGetToken(runningContext, entitySicite.TargetEntityName, combValue.Value, out string token))
                    {
                        writer.Write(variable.GetDisplayPlain(runningContext, resource, options));
                        writer.Write(runningContext.GetString(relational.GetRelationalOperator()));
                        writer.Write(token);
                        return;
                    }
                }
            }

            writer.Write(variable.GetDisplayPlain(runningContext, resource, options));
            writer.Write(runningContext.GetString(relational.GetRelationalOperator()));
            writer.Write(value.GetDisplayPlain(runningContext, resource, options));
        }
    }
}