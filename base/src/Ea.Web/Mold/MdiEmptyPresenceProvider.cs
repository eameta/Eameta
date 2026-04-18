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
using System.Text;
using Ea.Design;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold;

/// <summary>
/// 工作页面空布局提供器
/// </summary>
sealed class MdiEmptyPresenceProvider : AbstractPresenceProvider
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="root"></param>
    /// <returns></returns>
    protected override MatchLevel Match(IRunningContext runningContext, Control root)
    {
        return root is Any
            ? MatchLevel.BestMatch
            : MatchLevel.Match;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="root"></param>
    protected override void Create(IRunningContext runningContext, Control root)
    {
        root.Controls.Clear();
        AddHeadAndBody(runningContext, root);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="root"></param>
    /// <returns></returns>
    public static (MdiHead, HtmlDiv) AddHeadAndBody(IRunningContext runningContext, Control root)
    {
        Kernel kernel = runningContext.Kernel;

        MdiHead head = ControlAnatomy.Create<MdiHead>(runningContext);
        head.AddCss(MdiHeadCssName.Default)
            .SetDesignTitle("页头")
            .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).SetDesignTitle("页头区").AppendTo(root.Controls).Controls);

        HtmlDiv body = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Body).SetDesignTitle("主体区").AppendTo(root.Controls).As<HtmlDiv>();
        return (head, body);
    }
}
