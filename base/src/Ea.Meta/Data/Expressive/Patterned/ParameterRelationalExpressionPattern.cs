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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 参数的关系表达式
    /// </summary>
    /// <remarks>
    /// 匹配条件保持“参数可位于关系表达式任意一侧”，不在此处排除“变量 == 参数”等更具体的形态；
    /// 与字段类模式的竞争统一由 <see cref="Priority"/> 裁决，避免改变本模式的可达范围。
    /// </remarks>
    public sealed class ParameterRelationalExpressionPattern : AbstractSpecialExpressionPattern
    {
        /// <summary>
        /// 优先级（低于字段类模式）
        /// </summary>
        /// <remarks>
        /// 字段/引用字段参与的关系表达式（如“引用字段 == 参数”）应优先命中字段类模式，
        /// 参数关系模式只在没有更具体的模式匹配时兜底，因此显式声明为低优先级。
        /// </remarks>
        protected override int Priority
        {
            get { return -1; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof(EqExpression));
            types.Add(typeof(GeExpression));
            types.Add(typeof(GtExpression));
            types.Add(typeof(LeExpression));
            types.Add(typeof(LtExpression));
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
            RelationalExpression relational = (RelationalExpression)expression;
            ParameterExpression parameterExpression;
            if (relational.Left is ParameterExpression)
            {
                parameterExpression = (ParameterExpression)relational.Left;
            }
            else if (relational.Right is ParameterExpression)
            {
                parameterExpression = (ParameterExpression)relational.Right;
            }
            else
            {
                return false;
            }
            
            if (!resource.Parameters.TryGet(runningContext, parameterExpression.Name, out IParameter parameter))
            {
                return false;
            }

            return BaseTypeUtil.IsBaseType(parameter.Type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        protected override Expression CreateStandard(IRunningContext runningContext, ExpressionResource expressionResource)
        {
            IParameter parameter = expressionResource.Parameters.FirstOrDefault(parameter => !parameter.IsGlobal && BaseTypeUtil.IsBaseType(parameter.Type), null);
            if (parameter == null)
            {
                parameter = expressionResource.Parameters.FirstOrDefault(parameter => BaseTypeUtil.IsBaseType(parameter.Type), null);
            }
            object emptyValue = DataTypeFactory.Instance.GetDefault(parameter.Type).EmptyValue;
            return new EqExpression(new ParameterExpression(parameter.Name), ValueExpression.Create(emptyValue));
        }
    }
}
