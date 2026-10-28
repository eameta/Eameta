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

using Ea.Data;
using Ea.Json;
using Ea.Net;
using Ea.Web.Script;
using Ea.Web.UI.Designable;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.Field;

/// <summary>
/// 
/// </summary>
[Script(AfterImports = new string[] { "Ea.Web.Resources.jquery.jsonview.js" })]
[DataControlDescription(DataControlTargets.View, typeof(AbstractTextBfield), FilterType = typeof(ControlFilter))]
[ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
[XmlSerializable]
[GuidAttribute("0aa0a203-cff6-4e19-81e6-850afbd0791a")] //03a2a00af6cf194e81e6850afbd0791a
public sealed class TextBfieldJsonView : AbstractBfieldControl<AbstractTextBfield>
{
    readonly HtmlDiv div;

    /// <summary>
    /// 
    /// </summary>
    public TextBfieldJsonView()
    {
        Controls.Add(div = new HtmlDiv());
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        try
        {
            Edata data = DataContext.Get<Edata>(DataName);
            string value = data.GetString(Bfield.EntityFieldName);

            if (string.IsNullOrEmpty(value))
            {
                Visible = false;
            }
            else
            {
                JsonNode json = JsonNode.Parse(value);
                Script.RegisterAfterJs(new JavascriptBuilder().JQuery(div).Append(".JSONView(").Append(json).Append(");"), isModule: true);
            }
        }
        catch (Exception ex)
        {
            div.SetHtmlContent("<pre>" + EaException.MessageAndStack(ex) + "</pre>");
            div.AddCss(AlertCssName.Alert, AlertCssName.AlertDanger);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void PreRenderOnDesigning()
    {
        base.PreRenderOnDesigning();

        div.SetHtmlContent("Display <strong>JSON</strong>");
    }

    /// <summary>
    /// 
    /// </summary>
    private sealed class ControlFilter : IDataControlFilter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="creationOptions"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, ControlCreationOptions creationOptions)
        {
            if (creationOptions.Bfield is LongTextBfield longBfield)
            {
                return longBfield.Formatting == Text.TextFormatting.Json;
            }
            else if (creationOptions.Bfield is TextBfield textBfield)
            {
                return textBfield.Formatting == Text.TextFormatting.Json;
            }
            return false;
        }
    }
}