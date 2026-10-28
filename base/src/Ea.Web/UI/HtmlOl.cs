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
    [Children(typeof(HtmlLi), false, Repeatable = true)]
    [XmlSerializable]
    [HtmlTag(HtmlTag.Ol)]
    [ControlTag(ControlTag.Repeatable)]
    [GuidAttribute("b2d77403-da51-4774-a038-0ffd4284aa15")] //0374d7b251da7447a0380ffd4284aa15
    public sealed class HtmlOl : AbstractHtmlLiContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlOl()
            : base(HtmlTag.Ol)
        {
        }
    }
}
