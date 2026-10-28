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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 简单搜索及按钮面板
    /// </summary>
    [ControlTag(ControlTag.Query)]
    [Children]
    [XmlSerializable]
    [GuidAttribute("dc409803-1996-47f4-91b8-467c196beb02")] //039840dc9619f44791b8467c196beb02
    public sealed class SimpleQueryAndButtonPanel : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 简单搜索及按钮面板
        /// </summary>
        public SimpleQueryAndButtonPanel(): base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!DataContext.Contains<QueryConditions>())
            {
                Visible = false;
                return;
            }

            AddAttribute("ea-input-hidden", ClientId);

            if (Form.TryGet(UniqueId, out bool value) && value)
            {
                AddCss("more");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            base.RenderChildren(writer);
            writer.RenderInputHidden(ClientId, UniqueId, Kernel.Plain.Serialize(Form.SafeGet<bool>(UniqueId, false)));
        }
    }
}
