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
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBfieldExpressionPattern<TF> : AbstractExpressionPattern, IBfieldExpressionPattern where TF : Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        public Type BfieldType
        {
            get { return typeof(TF); }
        }

        /// <summary>
        /// 模板优先级（数值越大越优先），默认为 0
        /// </summary>
        int IBfieldExpressionPattern.TemplatePriority
        {
            get { return TemplatePriority; }
        }

        /// <summary>
        /// 模板优先级（数值越大越优先），默认为 0
        /// </summary>
        /// <remarks>
        /// 仅用于决定同一业务元素下多个表达式样板的展示顺序，不影响表达式匹配裁决
        /// （后者使用 IExpressionPattern.Priority）。
        /// </remarks>
        protected virtual int TemplatePriority
        {
            get { return 0; }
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
        bool IBfieldExpressionPattern.Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, Bfield bfield, out Expression template)
        {
            if (bfield is TF)
            {
                return Match(runningContext, resource, sourcePrefix, joinPrefix, (TF)bfield, out template);
            }

            template = null;
            return false;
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
        protected abstract bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, TF bfield, out Expression template);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        protected static Expression Create(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, AbstractFieldBfield bfield)
        {
            VariableName variableName = new VariableName(sourcePrefix, joinPrefix, bfield.EntityField.Name);
            return variableName.CreateVariable();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        protected static Expression Create(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, EntityField field)
        {
            VariableName variableName = new VariableName(sourcePrefix, joinPrefix, field.Name);
            return variableName.CreateVariable();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        protected bool IsVariableMatch(IRunningContext runningContext, ExpressionResource resource, Expression left, Expression right)
        {
            return VariableExpression.EnsureLeftVariable(ref left, ref right) && IsMatch(runningContext, resource, left.As<VariableExpression>().VariableName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        protected bool IsVariableMatch(IRunningContext runningContext, ExpressionResource resource, ref Expression left, ref Expression right)
        {
            return VariableExpression.EnsureLeftVariable(ref left, ref right) && IsMatch(runningContext, resource, left.As<VariableExpression>().VariableName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected bool IsVariableMatch(IRunningContext runningContext, ExpressionResource resource, Expression expression)
        {
            return VariableExpression.IsVariable(expression) && IsMatch(runningContext, resource, expression.As<VariableExpression>().VariableName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        protected bool IsMatch(IRunningContext runningContext, ExpressionResource resource, VariableName variableName)
        {
            EntityField field = EntityVariable.GetField(runningContext.Service<IEntityService>().Configurator, resource, variableName);
            Bentity bentity = runningContext.Service<IBentityService>().Get(field.Parent.Name);
            Bfield bfield;
            if (bentity.Fields.TryGetByEntityItem(field.Name, out bfield))
            {
                return bfield is TF;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        protected static bool IsMatch(Expression left, Expression right, out VariableName variableName)
        {
            if (VariableExpression.EnsureLeftVariable(ref left, ref right))
            {
                variableName = left.As<VariableExpression>().VariableName;
                return true;
            }

            variableName = null;
            return false;
        }
    }
}
