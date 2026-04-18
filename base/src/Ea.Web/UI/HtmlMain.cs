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
    [Children]
    [HtmlTag(HtmlTag.Main)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("a0d86e03-c190-457d-b3ce-27e909021156")] //036ed8a090c17d45b3ce27e909021156
    public sealed class HtmlMain : AbstractHtmlContainerElementControl, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlMain()
            : base( HtmlTag.Main )
        {
        }
    }
}
