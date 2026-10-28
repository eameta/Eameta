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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 简单提交按钮
    /// </summary>
    [XmlSerializable]
    [Children]
    [GuidAttribute("6b778203-bcf7-47a2-807c-e623c62e1298")] //0382776bf7bca247807ce623c62e1298
    [HtmlTag(HtmlTag.Button)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Button))]
    public class HtmlClientPostButton: AbstractHtmlButton
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Attributes.Add(HtmlAttribute.Onclick, Script.GetNoneventPostBackJs());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes attributes)
        {
            base.PrepareAttributeJustRender(attributes);
            attributes.Add(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
        }
    }
}
