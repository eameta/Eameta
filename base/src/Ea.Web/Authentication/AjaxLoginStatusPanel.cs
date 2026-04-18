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
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 根据登录状态控制显示的面板
    /// </summary>
    [Children]
    [ControlTag(ControlTag.Application)]
    [HtmlTag(HtmlTag.Div)]
    [XmlSerializable]
    [GuidAttribute("e7d77403-54d9-48f8-83dc-7b0bf74e41c3")] //0374d7e7d954f84883dc7b0bf74e41c3
    public sealed class AjaxLoginStatusPanel : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 根据登录状态控制显示的面板
        /// </summary>
        public AjaxLoginStatusPanel()
            : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            AjaxLoginOptions ajaxLoginOptions = DataContext.Get<AjaxLoginOptions>();

            IsShowClientId = true;
            AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
            ajaxLoginOptions.Javascript.Append(ajaxLoginOptions.Manager)
                .Append(".addLoginingElement(")
                .String(ClientId)
                .Append(");");
        }
    }
}
