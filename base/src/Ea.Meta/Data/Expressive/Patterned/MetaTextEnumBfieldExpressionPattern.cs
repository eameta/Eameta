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
using System.Linq;
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaTextEnumBfieldExpressionPattern : AbstractTextBfieldExpressionPattern<MetaTextEnumBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof(EqExpression));
            types.Add(typeof(NeExpression));
            types.Add(typeof(InExpression));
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
            if (expression is RelationalExpression relational)
            {
                return relational != null && IsVariableMatch(runningContext, resource, relational.Left, relational.Right);
            }
            else if (expression is InExpression inExpression)
            {
                return IsVariableMatch(runningContext, resource, inExpression.Left) && IsAllStringValue(inExpression);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inExpression"></param>
        /// <returns></returns>
        internal static bool IsAllStringValue(InExpression inExpression)
        {
            bool first = true;
            foreach(Expression child in inExpression.Children)
            {
                if (first)
                {
                    first = false;
                    continue;
                }
                if (child is not StringExpression)
                {
                    return false;
                }
            }
            return true;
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
        protected override bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, MetaTextEnumBfield bfield, out Expression template)
        {
            MetaTextEnumItem item = bfield.GetItems(runningContext).FirstOrDefault();
            template = new EqExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield.EntityField), new StringExpression(item?.Key ?? string.Empty));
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
            Expression expression = flattenedExpression.Expression;
            if (TryGetBfield(runningContext, resource, expression, out MetaTextEnumBfield bfield))
            {
                // 与元枚举共用值替换逻辑：只替换 EQ/NE/IN 的值
                expression = MetaEnumBfieldExpressionPattern.ReplaceDisplayValues(expression, value => value is StringExpression stringValue
                    ? bfield.GetValueDisplayText(runningContext, stringValue.Value)
                    : null);
            }
            ExpressionDisplayTextPlain.GetInstance(runningContext.Kernel)
                .Write(runningContext, resource, expression, writer, options ?? ExpressionDisplayOptions.Default);
        }

        /// <summary>
        /// 获取表达式左侧变量对应的文本元枚举字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        private static bool TryGetBfield(IRunningContext runningContext, ExpressionResource resource, Expression expression, out MetaTextEnumBfield bfield)
        {
            bfield = null;

            VariableName variableName = null;
            if (expression is RelationalExpression relational)
            {
                Expression left = relational.Left;
                Expression right = relational.Right;
                if (VariableExpression.EnsureLeftVariable(ref left, ref right))
                {
                    variableName = (left as VariableExpression)?.VariableName;
                }
            }
            else if (expression is InExpression inExpression)
            {
                variableName = (inExpression.Left as VariableExpression)?.VariableName;
            }

            if (variableName == null)
            {
                return false;
            }

            EntityField field = EntityVariable.GetField(runningContext.Service<IEntityService>().Configurator, resource, variableName);
            Bentity bentity = runningContext.Service<IBentityService>().Get(field.Parent.Name);
            if (bentity.Fields.TryGetByEntityItem(field.Name, out Bfield target))
            {
                bfield = target as MetaTextEnumBfield;
            }
            return bfield != null;
        }
    }
}