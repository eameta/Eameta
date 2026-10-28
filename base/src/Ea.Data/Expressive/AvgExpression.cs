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
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, Category = FunctionCategory.Converge, ArgCount = 1)]
    public sealed class AvgExpression: FunctionExpression, IAggregationExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Avg";

        /// <summary>
        /// 
        /// </summary>
        public AvgExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argument"></param>
        public AvgExpression( Expression argument )
            : base( argument )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Token
        {
            get { return TOKEN; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Argument
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new AvgExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataType"></param>
        /// <param name="expressionContexts"></param>
        /// <returns></returns>
        object IAggregationExpression.Aggregate(IRunningContext runningContext, DataType dataType, IEnumerable<ExpressionContext> expressionContexts)
        {
            object sum = dataType.EmptyValue;
            int count = 0;
            foreach (ExpressionContext expressionContext in expressionContexts)
            {
                object value = Argument.Evaluate(runningContext, expressionContext, dataType.NetType);
                sum = Eval.Add(runningContext.Kernel, sum, value);
            }
            return count > 0 ? Eval.Divide(runningContext.Kernel, sum, count) : dataType.EmptyValue;
        }
    }
}
