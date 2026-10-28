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
        protected override bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, MetaTextEnumBfield bfield, out Expression template)
        {
            MetaTextEnumItem item = bfield.GetItems(runningContext).FirstOrDefault();
            template = new EqExpression(Create(runningContext, resource, sourcePrefix, joinPrefix, bfield.EntityField), new StringExpression(item?.Key ?? string.Empty));
            return true;
        }
    }
}