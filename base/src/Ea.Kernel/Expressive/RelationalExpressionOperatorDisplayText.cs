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
    public sealed class RelationalExpressionOperatorDisplayText : ExpressionDisplayText
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly RelationalExpressionOperatorDisplayText Eq = new RelationalExpressionOperatorDisplayText(RelationalOperator.Eq);
        /// <summary>
        /// 
        /// </summary>
        public static readonly RelationalExpressionOperatorDisplayText Ne = new RelationalExpressionOperatorDisplayText(RelationalOperator.Ne);
        /// <summary>
        /// 
        /// </summary>
        public static readonly RelationalExpressionOperatorDisplayText Ge = new RelationalExpressionOperatorDisplayText(RelationalOperator.Ge);
        /// <summary>
        /// 
        /// </summary>
        public static readonly RelationalExpressionOperatorDisplayText Gt = new RelationalExpressionOperatorDisplayText(RelationalOperator.Gt);
        /// <summary>
        /// 
        /// </summary>
        public static readonly RelationalExpressionOperatorDisplayText Le = new RelationalExpressionOperatorDisplayText(RelationalOperator.Le);
        /// <summary>
        /// 
        /// </summary>
        public static readonly RelationalExpressionOperatorDisplayText Lt = new RelationalExpressionOperatorDisplayText(RelationalOperator.Lt);

        private readonly RelationalOperator _operator;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operator"></param>
        private RelationalExpressionOperatorDisplayText(RelationalOperator @operator)
        {
            _operator = @operator;
        }

        /// <summary>
        /// 
        /// </summary>
        public RelationalOperator Operator
        {
            get { return _operator; }
        }
    }
}
