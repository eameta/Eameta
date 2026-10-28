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
using Ea.Expressive.SystemParameters;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DateTimeBfieldAddExpressionPattern : AbstractDateTimeBfieldExpressionPattern<AbstractDateTimeBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>b
        /// <param name="right"></param>
        /// <returns></returns>
        protected override bool IsMatchRight(IRunningContext runningContext, ExpressionResource resource, Expression right)
        {
            return right is DateAddExpression;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <returns></returns>
        protected override Expression CreateRight(IRunningContext runningContext, ExpressionResource resource)
        {
            return new DateAddExpression(new StringExpression("day"), new Int32Expression(1), ParameterExpression.CreateSystem<CurrentDateTimeParameter>());
        }
    }
}
