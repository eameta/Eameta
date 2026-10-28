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
using Ea.Web.Responsive;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Field;

/// <summary>
/// 
/// </summary>
[DataControlDescription(DataControlTargets.Other, typeof(AbstractBiciteBfield), IsDefault = false)]
[ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
[XmlSerializable]
[GuidAttribute("4d339403-3b64-4347-82d6-1abafa13c916")] //0394334d643b474382d61abafa13c916
public sealed class BiciteBfieldRedirect: AbstractBfieldControl<AbstractBiciteBfield>
{
    BiciteResponders responders;

    /// <summary>
    /// 
    /// </summary>
    public BiciteResponders Responders
    {
        get => responders??= new BiciteResponders(this, nameof(Responders));
        set
        {
            if (value != null)
            {
                value.PropertyName = nameof(Responders);
                value.SetParentMetaModel(this);
            }
            responders = value;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        Edata data = GetEdata(DataContext);
        DataKey dataKey = data.GetDataKey(Bfield.EntityBicite);
        if (dataKey.IsEmpty)
        {
            return;
        }

        // 获取响应者
        Bentity bentity = GetBentity(dataKey.EntitySn);
        Responder responder;
        if (Responders.TryGetResponder(RunningContext, bentity.EntityName, out ResponderKey responderKey))
        {
            responder = Responder.Get(RunningContext, responderKey);
        }
        else
        {
            return;
        }

        UrlBuilder urlBuilder = new UrlBuilder(responder);
        ((IEdataLocalizer)responder.GetExtension(RunningContext)).AddParametersTo(RunningContext, dataKey, urlBuilder.Parameters);
        HttpContext.Redirect(Kernel, urlBuilder.ToAbsoluteUrl(RunningContext, Request));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected internal override void RenderOnDesigning(HtmlWriter writer)
    {
        writer.AddAttribute(HtmlAttribute.Id, ClientId);
        writer.AddAttribute(HtmlAttribute.Class, "badge bg-warning fw-normal");
        writer.RenderBeginTag(HtmlTag.Bdo);
        writer.Write(GetString(GetType()) ?? GetType().Name);
        writer.RenderEndTag();
    }
}
