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
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Binary, ArgCount = 1, ArgOptional = 1)]
    public sealed class BytesToBase64Expression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "BytesToBase64";

        /// <summary>
        /// 
        /// </summary>
        public BytesToBase64Expression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        public BytesToBase64Expression(Expression bytes) : this(bytes, new StringExpression("None"))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        public BytesToBase64Expression(Expression bytes, Expression options) : base(bytes, options)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Bytes
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Options
        {
            get { return Children.Count == 2 ? Children[1]: null; }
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
            return new BytesToBase64Expression();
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
            byte[] bytes = Bytes.EvaluateInternal<byte[]>(runningContext, expressionContext);
            if (IsNullOrEmpty(Options))
            {
                return Convert.ToBase64String(bytes);
            }
            else
            {
                string options = Options.EvaluateInternal<string>(runningContext, expressionContext);
                if ("InsertLineBreaks".Equals(options, StringComparison.OrdinalIgnoreCase))
                {
                    return Convert.ToBase64String(bytes, Base64FormattingOptions.InsertLineBreaks);
                }
                else
                {
                    return Convert.ToBase64String(bytes);
                }
            }
        }
    }
}
