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
using System.Globalization;
using System.Text;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class JavascriptLang
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly JavascriptLang Empty = new JavascriptLang(CultureInfo.InvariantCulture, String.Empty, String.Empty, null);

        private readonly CultureInfo culture;
        private readonly string content;
        private readonly string hash;
        private readonly string error;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        /// <param name="content"></param>
        /// <param name="hash"></param>
        /// <param name="error"></param>
        internal JavascriptLang(CultureInfo culture, string content, string hash, string error)
        {
            this.culture = culture;
            this.content = content;
            this.hash = hash;
            this.error = error;
        }

        /// <summary>
        /// 
        /// </summary>
        public CultureInfo Culture
        {
            get { return culture; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Content
        {
            get { return content; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get { return hash; }
        }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Error
        {
            get { return error; }
        }
    }
}
