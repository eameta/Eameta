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
using System.ComponentModel;
using System.Text;
using Ea.Data;
using Ea.Expressive;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    sealed class IntCiteBfieldExpressionShortcutSelect : AbstractCiteBfieldExpressionShortcutSelect<IntCiteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        protected override void AddDirects(ICollection<UsualExpression> expressions)
        {
            base.AddDirects(expressions);
            foreach(Edata data in Bfield.GetAll(RunningContext))
            {
                UsualExpression usualExpression = new(data.GetToken(Kernel), ValueExpression.Create(data.IntId));
                expressions.Add(usualExpression);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        protected override void AddQueriable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityField field)
        {
            if (!Bfield.EntityIntCite.IsCompatible(field))
            {
                return;
            }

            VariableExpression variableExpression = new VariableName(sourcePrefix, joinPrefix, field.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, variableExpression), variableExpression)
            {
                Comment = GetBentity(field.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="intCite"></param>
        protected override void AddQueriable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityIntCite intCite)
        {
            if (!Bfield.EntityIntCite.IsCompatible(intCite))
            {
                return;
            }

            VariableExpression variableExpression = new VariableName(sourcePrefix, joinPrefix, intCite.LocalIdField.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, variableExpression), variableExpression)
            {
                Comment = GetBentity(intCite.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        protected override void AddVariable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityField field)
        {
            if (!Bfield.EntityIntCite.IsCompatible(field))
            {
                return;
            }

            Expression variableExpression = new VariableName(sourcePrefix, joinPrefix, field.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, variableExpression), variableExpression)
            {
                Comment = GetBentity(field.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="intCite"></param>
        protected override void AddVariable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityIntCite intCite)
        {
            if (!Bfield.EntityIntCite.IsCompatible(intCite))
            {
                return;
            }

            Expression variableExpression = new VariableName(sourcePrefix, joinPrefix, intCite.LocalIdField.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, variableExpression), variableExpression)
            {
                Comment = GetBentity(intCite.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        #region 参数

        /// <summary>
        /// 判断参数是否匹配
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        protected override bool IsMatch(IParameter parameter)
        {
            if (parameter.Type != typeof(Int32))
            {
                return false;
            }

            // 有实体语义的参数（如当前用户的表序）必须与引用目标表匹配
            if (parameter is IEdataParameter edataParameter)
            {
                return edataParameter.IsMatch(RunningContext, Service<IEntityService>().Configurator, Bfield.EntityIntCite.TargetEntityName);
            }

            return true;
        }

        #endregion
    }
}
