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
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractDateTimeOffsetBfieldExpressionPattern<TF>: AbstractFieldBfieldExpressionPattern<TF> where TF: AbstractFieldBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof(LtExpression));
            types.Add(typeof(LeExpression));
            types.Add(typeof(GtExpression));
            types.Add(typeof(GeExpression));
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
            if (relationalExpression == null)
            {
                return false;
            }

            Expression left = relationalExpression.Left;
            Expression right = relationalExpression.Right;
            return IsVariableMatch(runningContext, resource, ref left, ref right)
                && IsMatchRight(runningContext, resource, right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        protected virtual bool IsMatchRight(IRunningContext runningContext, ExpressionResource resource, Expression right)
        {
            // 绝对时间与日期加和运算的结果类型不一致，不能作为比较的右值
            return !(right is DateAddExpression);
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
            template = new LeExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield), CreateRight(runningContext, resource));
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <returns></returns>
        protected abstract Expression CreateRight(IRunningContext runningContext, ExpressionResource resource);
    }
}
