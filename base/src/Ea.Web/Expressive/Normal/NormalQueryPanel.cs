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
    /// 普通搜索面板
    /// </summary>
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Query)]
    [Children]
    [XmlSerializable]
    [GuidAttribute("4f458a03-d31e-486b-af99-98cd090b803b")] //038a454f1ed36b48af9998cd090b803b
    public sealed class NormalQueryPanel : AbstractHtmlContainerElementControl, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public NormalQueryPanel() : base(HtmlTag.Div)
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
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            SetDynamicPresence(runningContext.Kernel.GetTypeId<NormalQueryPanelDynamicPresence>());
        }
    }
}
