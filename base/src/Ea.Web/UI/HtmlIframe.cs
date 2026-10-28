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
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Iframe)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("b0d77403-a5a0-47c9-8174-24b084710528")] //0374d7b0a0a5c947817424b084710528
    public sealed class HtmlIframe: AbstractHtmlElementControl
    {
        private string src;
        private bool viewport;
        private int heightOffset;
        private string name;

        /// <summary>
        /// 
        /// </summary>
        public HtmlIframe()
            : base(HtmlTag.Iframe)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public string Src
        {
            get { return src; }
            set { src = value; }
        }

        /// <summary>
        /// 调整到当前视口大小
        /// </summary>
        public bool Viewport
        {
            get { return viewport; }
            set { viewport = value; }
        }

        /// <summary>
        /// 高度偏移（相对于视口大小）
        /// </summary>
        public int HeightOffset
        {
            get { return heightOffset; }
            set { heightOffset = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes value)
        {
            base.PrepareAttributeJustRender(value);

            if (!String.IsNullOrEmpty(src))
            {
                value.Add(HtmlAttribute.Src, src);
            }

            value.Add(HtmlAttribute.Name, string.IsNullOrEmpty(name) ? UniqueId : name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            if (viewport)
            {
                IsShowClientId = true;
            }

            base.Render(writer);

            if(viewport)
            {
                Script.RegisterAfterJs(new StringBuilder("Ea.UI.viewportHeight('").Append(ClientId).Append("',").Append(heightOffset).Append(");").ToString());
            }
        }
    }
}
