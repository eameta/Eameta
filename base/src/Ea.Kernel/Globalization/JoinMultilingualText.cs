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
    public sealed class JoinMultilingualText: MultilingualText
    {
        private readonly MultilingualText separator;
        private readonly MultilingualText[] segments;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="separator"></param>
        /// <param name="segments"></param>
        public JoinMultilingualText(MultilingualText separator, MultilingualText[] segments)
        {
            this.separator = separator;
            this.segments = segments;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
        {
            if (segments == null || segments.Length == 0)
            {
                return null;
            }

            StringBuilder builder = new StringBuilder();
            bool first = true;
            foreach(MultilingualText segment in segments)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(separator.Get(runningContext, culture));
                }
                builder.Append(segment.Get(runningContext, culture));
            }

            return builder.ToString();
        }
    }
}
