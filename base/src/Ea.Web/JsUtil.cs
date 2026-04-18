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
using System.Text.RegularExpressions;
using System.Web;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public static class JsUtil
    {
        /// <summary>
        /// 
        /// </summary>
        public const string HREF_JS_VOID0 = "javascript:void(0);";

        /// <summary>
        /// 
        /// </summary>
        public const string NULL = "null";

        /// <summary>
        /// 
        /// </summary>
        public const string TRUE = "true";

        /// <summary>
        /// 
        /// </summary>
        public const string FALSE = "false";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="statement"></param>
        /// <returns></returns>
        public static string BuildHrefJs(string statement)
        {
            return string.Concat("javascript:", statement ?? string.Empty, ";");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string Escape(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            // 转义JavaScript特殊字符
            StringBuilder sb = new StringBuilder();
            foreach (char c in input)
            {
                switch (c)
                {
                    case '\\': sb.Append("\\\\"); break;
                    case '\'': sb.Append("\\'"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '/': sb.Append("\\/"); break; // 防XSS关键
                    default:
                        sb.Append(c);
                        break;
                }
            }

            string processed = sb.ToString();
            if (processed.Contains("<script", StringComparison.OrdinalIgnoreCase))
            {
                processed = processed.Replace("<script", "<scr'+'ipt", StringComparison.OrdinalIgnoreCase);
            }

            return processed;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ToJs(bool value)
        {
            return value ? TRUE : FALSE;
        }
    }
}
