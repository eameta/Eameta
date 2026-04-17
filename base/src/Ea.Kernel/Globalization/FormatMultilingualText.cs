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

using System.Globalization;
using System.Text;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class FormatMultilingualText : MultilingualText
    {
        private readonly MultilingualText format;
        private readonly MultilingualText[] args;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public FormatMultilingualText(MultilingualText format, params MultilingualText[] args)
        {
            this.format = format;
            this.args = args;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        public FormatMultilingualText(object format, params MultilingualText[] args)
        {
            this.format = new ObjectMultilingualText(format);
            this.args = args;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
        {
            string formatText = format.Get(runningContext, culture);
            if (string.IsNullOrEmpty(formatText))
            {
                return formatText;
            }

            object[] argTexts = new object[args.Length];
            for(int i = 0; i < argTexts.Length; i++)
            {
                argTexts[i] = args[i].Get(runningContext, culture);
            }
            return Formatter.String(formatText, argTexts);
        }
    }
}
