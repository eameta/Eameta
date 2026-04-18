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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Globalization;
using Ea.Net;
using Ea.Text;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 格式文本容器
    /// </summary>
    [XmlSerializable]
    [Children]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Text))]
    [GuidAttribute("b3d77403-6c99-4de6-a208-175362a893d5")] //0374d7b3996ce64da208175362a893d5
    public sealed class HtmlFormatText: Control
    {
        /// <summary>
        /// 格式文本
        /// </summary>
        public AbstractText Format
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public HtmlFormatText SetFormat(AbstractText value)
        {
            Format = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            if (Format == null)
            {
                base.Render(writer);
                return;
            }

            string evaluatedFormat = Format.Get(RunningContext);
            FormatStringSegment[] segments = Formatter.ParseFormatString(evaluatedFormat);

            foreach(FormatStringSegment segment in segments)
            {
                FormatStringTextSegment textSegment = segment as FormatStringTextSegment;
                if (textSegment != null)
                {
                    HttpUtil.HtmlEncode(textSegment.Text, writer);
                }
                else
                {
                    FormatStringTokenSegment tokenSegment = (FormatStringTokenSegment) segment;
                    if (tokenSegment.Index >= 0 && tokenSegment.Index < Controls.Count)
                    {
                        Controls[tokenSegment.Index].RenderControl(writer);
                    }
                }
            }
        }
    }
}
