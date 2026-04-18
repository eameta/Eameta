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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Xml;
using log4net.Core;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Td)]
    [ControlTag(ControlTag.Repeatable)]
    [SpecialParent(typeof (TableColumn), true)]
    [GuidAttribute("f3cb8803-889f-42cb-9161-87847fc4dc8e")] //0388cbf39f88cb42916187847fc4dc8e
    public sealed class TableCollapseTogglerCell : TableCell
    {
        private string toggleTarget;

        /// <summary>
        /// 常用切换目标
        /// </summary>
        [XmlIgnoreValue(CollapseToggleTarget.None)]
        public CollapseToggleTarget UsualTarget
        {
            get;
            set;
        } = CollapseToggleTarget.None;

        /// <summary>
        /// 
        /// </summary>
        public string Target
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (UsualTarget == CollapseToggleTarget.None)
            {
                toggleTarget = Target;
            }
            else if (UsualTarget == CollapseToggleTarget.Next)
            {
                // 下一个单元格
                Control next = Parent.Controls.GetNext(this);
                if (next != null)
                {
                    toggleTarget = $"#{next.ClientId}";
                    next.As<TableCell>().SetIsShowClientId(true);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, "collapse-toggler");
            writer.AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
            if (!string.IsNullOrEmpty(toggleTarget))
            {
                writer.AddAttribute("data-bs-toggle", "collapse");
                writer.AddAttribute("data-bs-target", toggleTarget);
            }
            writer.RenderBeginTag(HtmlTag.A);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            CssName.Add(TextCssName.TextCenter);
            AddStyle(HtmlStyle.Width, 3);
        }
    }
}