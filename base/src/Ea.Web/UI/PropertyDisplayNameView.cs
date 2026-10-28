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


using Ea.Net;
using Ea.Web.Iconic;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
/// <typeparam name="T"></typeparam>
public sealed class PropertyDisplayNameView<T> : AbstractHtmlElementControl
{
    /// <summary>
    /// 
    /// </summary>
    public PropertyDisplayNameView() : base(HtmlTag.Span)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="name"></param>
    public PropertyDisplayNameView(string name) : this()
    {
        Name = name;
    }

    /// <summary>
    /// 属性名
    /// </summary>
    public string Name
    {
        get;
        set;
    }

    /// <summary>
    /// 提示资源名
    /// </summary>
    public string TipName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected override void RenderChildren(HtmlWriter writer)
    {
        string displayName = GetPropertyString<T>(Name) ?? Name;
        HttpUtil.HtmlEncode(displayName, writer);

        string tip = GetPropertyRes<T>(Name, TipName ?? "Schema");
        if (!string.IsNullOrEmpty(tip))
        {
            writer.AddAttribute(HtmlAttribute.Title, tip);
            writer.AddAttribute(HtmlAttribute.Class, "icon icon-sm ms-1");
            writer.RenderBeginTag(HtmlTag.I);
            if (Service<IIconService>().TryGet(new EnumIconKey(Icons.Info), out Icon icon))
            {
                writer.Write(icon.GetHtml());
            }
            writer.RenderEndTag();
        }
    }
}
