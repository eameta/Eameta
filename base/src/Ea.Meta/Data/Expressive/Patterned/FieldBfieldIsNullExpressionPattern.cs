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

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class FieldBfieldIsNullExpressionPattern : AbstractFieldBfieldExpressionPattern<AbstractFieldBfield>
    {
        /// <summary>
        /// 模板优先级（通用模板排在字段类型专属模板之后）
        /// </summary>
        /// <remarks>“是否空引用”对所有字段类型都可用，属于通用模板，展示顺序应略后于“等于/不等于”等专属模式。</remarks>
        protected override int TemplatePriority
        {
            get { return -1; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof(IsNullExpression));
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
            if (expression is IsNullExpression isNullExpression)
            {
                if (isNullExpression.Argument is VariableExpression variableExpression)
                {
                    return IsMatch(runningContext, resource, variableExpression.VariableName);
                }
            }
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
        protected override bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, AbstractFieldBfield bfield, out Expression template)
        {
            template = new IsNullExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield));
            return true;
        }
    }
}
