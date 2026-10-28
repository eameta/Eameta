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
using Ea.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Ea.Expressive
{
    /// <summary>
    /// 遵循 RFC 3986 标准，仅对 URL 中不允许直接出现的字符进行编码。允许保留的字符包括：A-Za-z0-9-._~（连字符、下划线、句点、波浪号），以及部分具有特殊含义的符号（如/在路径中、?在查询参数前等，视上下文而定）。
    /// 将空格编码为%20（符合标准 URL 编码规范）。编码后的十六进制部分为大写（如%E4%BD%A0）。适用于编码 URL 的路径、查询参数值、片段等部分，严格遵循 URI 规范，确保 URL 格式合法性。
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Web, ArgCount = 1)]
    public sealed class UriEscapeDataStringExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "UriEscapeDataString";

        /// <summary>
        /// 
        /// </summary>
        public UriEscapeDataStringExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public UriEscapeDataStringExpression(Expression text) : base(text)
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
            return new UriEscapeDataStringExpression();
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
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }
            return Uri.EscapeDataString(text);
        }
    }
}
