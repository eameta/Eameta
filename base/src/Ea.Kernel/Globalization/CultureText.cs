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
using System.Threading;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CultureText
    {
        private readonly CultureInfo culture;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        public CultureText(CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(culture), culture);
            this.culture = culture;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        /// <param name="text"></param>
        public CultureText(CultureInfo culture, string text): this(culture)
        {
            Text = text;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public CultureText(string text)
            : this(Thread.CurrentThread.CurrentUICulture, text)
        {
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
        public string Text
        {
            get;
            set;
        }
    }
}
