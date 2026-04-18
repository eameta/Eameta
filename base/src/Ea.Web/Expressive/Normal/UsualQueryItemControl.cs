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

using Ea.Authorization;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Normal;
using Ea.Data.Expressive.Usual;
using Ea.Expressive;
using Ea.Net;
using Ea.Web.Expressive.Patterned;
using Ea.Web.Expressive.Usual;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.Expressive.Normal;

/// <summary>
/// 常用查询项控件，用于在查询面板中进行常用查询条件切换
/// </summary>
[Childfree]
[XmlSerializable]
[GuidAttribute("245e9f03-2e5d-448b-ac3a-3a47ad4153e8")] //039f5e245d2e8b44ac3a3a47ad4153e8
[ControlTag(ControlTag.Query)]
public sealed class UsualQueryItemControl: AbstractQueryItemControl
{
    readonly UsualQuerySelect select;

    /// <summary>
    /// 
    /// </summary>
    public UsualQueryItemControl()
    {
        Body.Add(select = new UsualQuerySelect());
    }

    /// <summary>
    /// 仅允许管理员
    /// </summary>
    [XmlIgnoreValue(true)]
    public bool OnlyAdministrators
    {
        get;
        set;
    } = true;

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        if (OnlyAdministrators && !Principal.Current.IsInRole(SystemRoles.Administrators))
        {
            Visible = false;
            return;
        }

        if (Label.Count == 0 && LabelText == null)
        {
            LabelText = GetString(UsualText.UsualQuery);
        }

        BindSelect();
    }

    /// <summary>
    /// 
    /// </summary>
    private void BindSelect()
    {
        Control target = Closest<Control>(control => control.DataResource.MultiItems.Contains<Edata>());
        if (target == null)
        {
            Visible = false;
            return;
        }

        select.EntityName = target.DataResource.MultiItems.Get<Edata>(string.Empty).GetSpec<Entity>().Name;
        if (Service<IUsualQueryService>().GetAll(select.EntityName).Count == 0)
        {
            Visible = false;
            return;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void PreRenderOnDesigning()
    {
        base.PreRenderOnDesigning();

        if (Label.Count == 0 && LabelText == null)
        {
            LabelText = GetString(UsualText.UsualQuery);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="prodromal"></param>
    protected override void CollectControl(bool prodromal)
    {
        BindSelect();
        base.CollectControl(prodromal);
    }
}
