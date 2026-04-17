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
using System.Linq;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 耗时记录标签（用于合并具有相同标签的耗时项）
    /// </summary>
    public sealed class TimeconsumingTag
    {
        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count
        {
            get;
            set;
        }

        /// <summary>
        /// 总时长
        /// </summary>
        public long Total
        {
            get;
            set;
        }

        /// <summary>
        /// 单次最大时长项
        /// </summary>
        public TimeconsumingItem MaxOne
        {
            get;
            set;
        }

        /// <summary>
        /// 来源计时项（用于避免上下级重复统计）
        /// </summary>
        internal int Source
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        internal void WriteTo(StringBuilder builder)
        {
            builder.Append("<tr>")
                .Append("<td class=\"text-nowrap\">").Append(Name).Append("</td>")
                .Append("<td class=\"text-nowrap text-center\">").Append(Count).Append("</td>")
                .Append("<td class=\"text-nowrap text-end\">").Append(Formatter.TimeSpan(new TimeSpan(Total), TimeUnit.Millisecond, 3)).Append("</td>")
                .Append("<td class=\"text-nowrap text-truncate\"><small class=\"d-inline-block\" style=\"width:50rem\">").AppendFormat(" (#{0} \"{1}\" {2})", MaxOne.Id, MaxOne.Comment, Formatter.TimeSpan(new TimeSpan(MaxOne.ElapsedTicks), TimeUnit.Microsecond, 0)).Append("</small></td>")
                .Append("</tr>");
        }
    }
}
