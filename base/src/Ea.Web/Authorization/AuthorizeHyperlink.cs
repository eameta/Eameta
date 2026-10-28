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
using Ea.Authorization;
using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 授权链接
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Other))]
    [Children]
    [XmlSerializable]
    [GuidAttribute("b08f9703-9c22-4bff-a1a5-16d7d66ab8e6")] //03978fb0229cff4ba1a516d7d66ab8e6
    public sealed class AuthorizeHyperlink: AbstractHtmlA
    {
        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            Edata roleData = DataContext.Get<Edata>();
            DataKey roleKey = roleData.DataKey;
            SetResponder<Authorize>();
            AddParameter(Authorize.PARAM_ROLE, roleKey);

            AddCss(BtnCssName.Btn, BtnCssName.BtnInline);

            if (Service<IRightService>().GetRoleRight(RunningContext, roleKey).IsEmpty)
            {
                AddCss(BtnCssName.BtnOutlineSecondary);
                SetContent("新增授权");
            }
            else
            {
                AddCss(BtnCssName.BtnOutlinePrimary);
                SetContent("修改授权");
            }
        }
    }
}
