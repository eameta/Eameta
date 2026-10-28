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
using System.IO;
using System.Text;

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DynamicTextExpressionSegment : DynamicTextSegment
    {
        private readonly string value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public DynamicTextExpressionSegment(string value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="writer"></param>
        protected override void Evaluate(IRunningContext runningContext, ExpressionContext expressionContext, StreamWriter writer)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            Expression expression = ExpressionParser.Parse(runningContext.Kernel, value);
            string evaluatedValue = runningContext.Kernel.Plain.Serialize(expression.Evaluate<object>(runningContext, expressionContext));
            writer.Write(evaluatedValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return string.Concat("<%", value, "%>");
        }
    }
}