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
    /// 表单数据编码，且%后的十六进制数为大写，除了字母、数字和少数符号（-._）外，其他字符（包括~波浪号）都会被编码。例如，~会被编码为%7E。
    /// 将空格编码为+（这是application/x-www-form-urlencoded格式的专用约定，主要用于表单提交场景）。
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Web, ArgCount = 1)]
    public sealed class UrlEncodeUpperExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "UrlEncodeUpper";

        /// <summary>
        /// 
        /// </summary>
        public UrlEncodeUpperExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public UrlEncodeUpperExpression(Expression text) : base(text)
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
            return new UrlEncodeUpperExpression();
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

            StringBuilder toUpperBuilder = new StringBuilder(HttpUtility.UrlEncode(text));

            // 遍历 StringBuilder，查找 '%' 字符
            for (int i = 0; i < toUpperBuilder.Length; i++)
            {
                if (toUpperBuilder[i] == '%' && i + 2 < toUpperBuilder.Length)
                {
                    // 将接下来的两个字符转换为大写
                    toUpperBuilder[i + 1] = char.ToUpper(toUpperBuilder[i + 1]);
                    toUpperBuilder[i + 2] = char.ToUpper(toUpperBuilder[i + 2]);
                    i += 2; // 跳过已经处理的两个十六进制数字
                }
            }

            return toUpperBuilder.ToString();
        }
    }
}
