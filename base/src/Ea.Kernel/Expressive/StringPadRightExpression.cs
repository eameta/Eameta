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

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Text, ArgCount = 3)]
    public sealed class StringPadRightExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "StringPadRight";

        /// <summary>
        /// 
        /// </summary>
        public StringPadRightExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="totalWidth"></param>
        /// <param name="paddingChar"></param>
        public StringPadRightExpression(Expression text, Expression totalWidth, Expression paddingChar) : base(text, totalWidth, paddingChar)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Text
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression TotalWidth
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression PaddingChar
        {
            get { return Children[2]; }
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
        /// <returns></returns>
        protected override Expression Create()
        {
            return new StringPadRightExpression();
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
            string text = Text.EvaluateInternal<string>(runningContext, expressionContext);
            int totalWidth = TotalWidth.EvaluateInternal<int>(runningContext, expressionContext);
            string paddingChar = PaddingChar.EvaluateInternal<string>(runningContext, expressionContext);
            return text.PadRight(totalWidth, paddingChar[0]);
        }
    }
}
