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
    [HtmlTag(HtmlTag.Ul)]
    [ControlTag(ControlTag.Repeatable)]
    [GuidAttribute("b3d77403-1dbc-4929-898e-bc3c08f5c1a1")] //0374d7b3bc1d2949898ebc3c08f5c1a1
    public sealed class HtmlUl : AbstractHtmlLiContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlUl()
            : base(HtmlTag.Ul)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isRepeatable"></param>
        public HtmlUl(bool isRepeatable)
            : base(HtmlTag.Ul)
        {
            IsRepeatable = isRepeatable;
        }
    }
}
