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
    /// Brotli解压缩
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Binary, ArgCount = 1)]
    public sealed class UnzipBrotliExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "UnzipBrotli";

        /// <summary>
        /// 
        /// </summary>
        public UnzipBrotliExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        public UnzipBrotliExpression(Expression input) : base(input)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Input
        {
            get { return Children[0]; }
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
            return new UnzipBrotliExpression();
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
            byte[] input = Input.EvaluateInternal<byte[]>(runningContext, expressionContext);
            return ZipUtil.UnzipBrotli(input);
        }
    }
}
