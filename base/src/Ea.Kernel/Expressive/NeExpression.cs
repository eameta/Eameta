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
    public sealed class NeExpression: RelationalExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string OPERATOR = "!=";

        /// <summary>
        /// 
        /// </summary>
        internal NeExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        public NeExpression( Expression left, Expression right ) : base( new Expression[]{left, right} )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Operator
        {
            get { return OPERATOR; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override RelationalOperator GetRelationalOperator()
        {
            return RelationalOperator.Ne;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override RelationalExpressionOperatorDisplayText OperatorDisplayText
        {
            get { return RelationalExpressionOperatorDisplayText.Ne; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal override OperatorPriority Priority
        {
            get { return OperatorPriority.Sixth; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new NeExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="leftValue"></param>
        /// <param name="rightValue"></param>
        /// <returns></returns>
        protected override bool Evaluate(IRunningContext runningContext, object leftValue, object rightValue)
        {
            return BaseTypeUtil.Compare(leftValue, rightValue) != 0;
        }
    }
}
