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
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LogicalExpressionOperatorDisplayText: ExpressionDisplayText
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly LogicalExpressionOperatorDisplayText And = new LogicalExpressionOperatorDisplayText(LogicalOperator.And);

        /// <summary>
        /// 
        /// </summary>
        public static readonly LogicalExpressionOperatorDisplayText Or = new LogicalExpressionOperatorDisplayText(LogicalOperator.Or);

        /// <summary>
        /// 
        /// </summary>
        public static readonly LogicalExpressionOperatorDisplayText Not = new LogicalExpressionOperatorDisplayText(LogicalOperator.Not);

        private readonly LogicalOperator _operator;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operator"></param>
        private LogicalExpressionOperatorDisplayText(LogicalOperator @operator)
        {
            _operator = @operator;
        }

        /// <summary>
        /// 
        /// </summary>
        public LogicalOperator Operator
        {
            get { return _operator; }
        }
    }
}
