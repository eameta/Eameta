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
using Ea.Web.Data;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Nav)]
    [DataItemResourceRequirement(typeof(WritablePagingInfo))]
    [DataItemResourceRequirement(typeof(PaginationOptions))]
    [GuidAttribute("bbd77403-fb58-4122-96d6-ce5a3dd5b51c")] //0374d7bb58fb224196d6ce5a3dd5b51c
    public sealed class PaginationLastHyperlink: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public PaginationLastHyperlink()
            : base(HtmlTag.A)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            WritablePagingInfo pagingInfo = DataContext.Get<WritablePagingInfo>();
            if (pagingInfo.Count > 0 && pagingInfo.Number < pagingInfo.Count)
            {
                PaginationOptions options = DataContext.Get<PaginationOptions>();
                Attributes.Add(HtmlAttribute.Href, JsUtil.BuildHrefJs(string.Concat(options.VariableName, ".a(", pagingInfo.Count, ")")));
            }
        }
    }
}
