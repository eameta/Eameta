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

using Antlr.Runtime;
using Ea.Data;
using Ea.Data.Expressive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class Int32ExpressionDisplayTextPlainAdapter: AbstractExpressionDisplayTextPlainAdapter<Int32ExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, Int32ExpressionDisplayText displayText, StringBuilder writer)
        {
            Int32Expression expression = displayText.Expression;
            if (expression.Value == int.MinValue)
            {
                writer.Append(runningContext.GetString(UsualText.Min));
                return;
            }
            else if (expression.Value == int.MaxValue)
            {
                writer.Append(runningContext.GetString(UsualText.Max));
                return;
            }

            // 下面处理字典值的情况
            Expression parent = expression.Parent;

            if (parent == null)
            {
                // 无上级表达式
                writer.Append(expression.Value);
                return;
            }

            Expression target;
            if (parent is RelationalExpression relationalExpression)
            {
                // 关系表达式
                target = relationalExpression.Right == expression ? relationalExpression.Left : relationalExpression.Right;
            }
            else if (parent is InExpression inExpression)
            {
                // In表达式
                target = inExpression.Left;
            }
            else
            {
                // 其它表达式
                writer.Append(expression.Value);
                return;
            }

            if (target is VariableExpression variableExpression)
            {
                VariableName variableName = variableExpression.VariableName;
                if (resource.Variables.TryGet(variableName.SourcePrefix, out DataItemResource dataItemResource))
                {
                    if (dataItemResource.TryGetSpec(out Entity entity))
                    {
                        if (!string.IsNullOrEmpty(variableName.JoinPrefix))
                        {
                            JoinSequence joinSequence = JoinSequence.Parse(runningContext, entity.Name, variableName.JoinPrefix);
                            entity = joinSequence.EndEntity;
                        }

                        // 可能是指向字典表的普通字段或字典表的值字段
                        Entity intIdEntity = null;
                        if (!entity.HasIntIdField)
                        {
                            // 指向字典表的普通项
                            if (entity.IntCites.TryFindByField(variableName.FieldName, out EntityIntCite entityIntCite))
                            {
                                intIdEntity = entityIntCite.TargetEntity;
                            }
                        }
                        else
                        {
                            if (entity.IntIdFieldName == variableName.FieldName)
                            {
                                intIdEntity = entity;
                            }
                            else
                            {
                                // 字典表里指向其它字典的普通字段
                                if (entity.IntCites.TryFindByField(variableName.FieldName, out EntityIntCite entityIntCite))
                                {
                                    intIdEntity = entityIntCite.TargetEntity;
                                }
                            }
                        }

                        if (intIdEntity != null)
                        {
                            if (Inquiry.TryGetToken(runningContext, new DataIntKey(intIdEntity.Sn, expression.Value), out string token))
                            {
                                writer.Append(token);
                                return;
                            }
                        }
                    }
                }
            }

            // 其它情况
            writer.Append(expression.Value);
            return;
        }
    }
}
