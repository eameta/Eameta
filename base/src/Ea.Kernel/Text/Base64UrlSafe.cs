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

namespace Ea.Text
{
    /// <summary>
    /// Url友好的BASE64编码，部分符号替换为适合Url的符号（Base64含有+/=，Base64UrlSafe含有-_没有填充符=）
    /// </summary>
    public static class Base64UrlSafe
    {
        private static readonly char[] Padding = new char[] {'='};

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetString(byte[] value)
        {
            if (value == null)
            {
                return null;
            }
            if (value.Length == 0)
            {
                return String.Empty;
            }
            return Convert.ToBase64String(value).TrimEnd(Padding).Replace('+', '-').Replace('/', '_');
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static byte[] GetBytes(string value)
        {
            if (value == null)
            {
                return null;
            }
            if (value.Length == 0)
            {
                return new byte[0];
            }
            value = value.Replace('_', '/').Replace('-', '+');
            switch (value.Length%4)
            {
                case 2:
                    value += "==";
                    break;
                case 3:
                    value += "=";
                    break;
            }
            return Convert.FromBase64String(value);
        }
    }
}
