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

using Ea.Data.Inner;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Inner;

/// <summary>
/// 
/// </summary>
[ControlTag(ControlTag.Other)]
[XmlSerializable]
[GuidAttribute("a2449403-2ea4-49d7-bffe-5b270febb249")] //039444a2a42ed749bffe5b270febb249
public sealed class BentityScalarBadge : AbstractHtmlElementControl
{
    /// <summary>
    /// 
    /// </summary>
    public BentityScalarBadge() : base(HtmlTag.Span)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override bool IsShowClientId { get => true; set {} }

    /// <summary>
    /// 
    /// </summary>
    [PropertyDesigner(DataType2 = typeof(BentityScalar))]
    public Comb BentityScalarId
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

        if (BentityScalarId.IsEmpty)
        {
            Visible = false;
            return;
        }

        AddAttribute("data-bentity-scalar", BentityScalarId.ToString());
        AddAttribute("data-url", $"{Request.PathBase}/sse/scalar/{BentityScalarId}");
        AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);

        Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".BentityScalarBadge();"));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
    {
        base.Initialize4NewDesigningImpl(runningContext);

        AddCss("badge-red");
    }
}
