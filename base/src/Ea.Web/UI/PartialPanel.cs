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
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 局部刷新面板，获取环境数据后到服务器端执行，然后在客户端呈现返回的内容
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [Children]
    [ControlTag(ControlTag.Other)]
    [GuidAttribute("6af58803-41e5-49f6-94a9-81e6035a8288")] //0388f56ae541f64994a981e6035a8288
    public sealed class PartialPanel: AbstractHtmlElementControl, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public PartialPanel(): base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsShowClientId
        {
            get => true;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            AddAttribute("ea-partial", "on");
        }
    }
}
