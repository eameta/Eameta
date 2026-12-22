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
    public sealed class MetaEnumBfieldExpressionPattern : AbstractInt32BfieldExpressionPattern<MetaEnumBfield>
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
                return IsVariableMatch(runningContext, resource, inExpression.Left) && IsAllIntValue(inExpression);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inExpression"></param>
        /// <returns></returns>
        private static bool IsAllIntValue(InExpression inExpression)
        {
            bool first = true;
            foreach(Expression child in inExpression.Children)
            {
                if (first)
                {
                    first = false;
                    continue;
                }
                if (child is not Int32Expression)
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
        protected override bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, MetaEnumBfield bfield, out Expression template)
        {
            template = new EqExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield.EntityField), new Int32Expression(0));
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
            if (TryGetBfield(runningContext, resource, expression, out MetaEnumBfield bfield))
            {
                expression = ReplaceDisplayValues(expression, value => value is Int32Expression int32Value
                    ? bfield.GetValueDisplayText(runningContext, int32Value.Value)
                    : null);
            }
            ExpressionDisplayTextPlain.GetInstance(runningContext.Kernel)
                .Write(runningContext, resource, expression, writer, options ?? ExpressionDisplayOptions.Default);
        }

        /// <summary>
        /// 把表达式中的枚举值替换为友好的项显示名（EQ/NE/IN）
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="getDisplayText">返回值对应的显示名，返回空表示不替换</param>
        /// <returns></returns>
        internal static Expression ReplaceDisplayValues(Expression expression, Func<Expression, string> getDisplayText)
        {
            if (expression is EqExpression eqExpression)
            {
                Expression right = ReplaceDisplayValue(eqExpression.Right, getDisplayText);
                return ReferenceEquals(right, eqExpression.Right) ? expression : new EqExpression(eqExpression.Left, right);
            }
            if (expression is NeExpression neExpression)
            {
                Expression right = ReplaceDisplayValue(neExpression.Right, getDisplayText);
                return ReferenceEquals(right, neExpression.Right) ? expression : new NeExpression(neExpression.Left, right);
            }
            if (expression is InExpression inExpression)
            {
                bool changed = false;
                Expression[] values = new Expression[inExpression.Children.Count - 1];
                for (int i = 1; i < inExpression.Children.Count; i++)
                {
                    Expression value = inExpression.Children[i];
                    values[i - 1] = ReplaceDisplayValue(value, getDisplayText);
                    changed |= !ReferenceEquals(values[i - 1], value);
                }
                return changed ? new InExpression(inExpression.Left, values) : expression;
            }
            return expression;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="getDisplayText"></param>
        /// <returns></returns>
        private static Expression ReplaceDisplayValue(Expression value, Func<Expression, string> getDisplayText)
        {
            string displayText = getDisplayText(value);
            return string.IsNullOrEmpty(displayText) ? value : new StringExpression(displayText);
        }

        /// <summary>
        /// 获取表达式左侧变量对应的元枚举字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        private static bool TryGetBfield(IRunningContext runningContext, ExpressionResource resource, Expression expression, out MetaEnumBfield bfield)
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
                bfield = target as MetaEnumBfield;
            }
            return bfield != null;
        }
    }
}