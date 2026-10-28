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

using Ea.Web.Css;
using Ea.Web.Mold;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.UI;

/// <summary>
/// 大屏页专用的可拖动面板（可以支持的效果：上下滚动、左右滚动）
/// </summary>
[XmlSerializable]
[HtmlTag(HtmlTag.Div)]
[SpecialParent]
[ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
[GuidAttribute("fd859d03-6d6c-407d-a575-377375302d53")] //039d85fd6c6d7d40a575377375302d53
public sealed class DashboardPanel: AbstractHtmlContainerElementControl
{
    /// <summary>
    /// 
    /// </summary>
    public DashboardPanel(): base(HtmlTag.Div)
    {
        AddCss(DashboardCssName.Panel);
    }

    /// <summary>
    /// 不允许设置样式名
    /// </summary>
    [XmlIgnore]
    public override CssName CssName
    {
        get => base.CssName;
        set => base.CssName = value;
    }

    /// <summary>
    /// 
    /// </summary>
    public int Left
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public int Top
    {
        get;
        set;
    }

    /// <summary>
    /// 宽度
    /// </summary>
    public int Width
    {
        get;
        set;
    } = 100;

    /// <summary>
    /// 高度
    /// </summary>
    public int Height
    {
        get;
        set;
    } = 100;

    /// <summary>
    /// 锁定坐标（设计时不允许拖动）
    /// </summary>
    [XmlIgnoreValue(false)]
    [PropertyDesigner(InstantSaving = true)]
    public bool LockCoordinate
    {
        get;
        set;
    }

    /// <summary>
    /// 不允许设置内嵌样式
    /// </summary>
    [XmlIgnore]
    public override HtmlInlineCssStyle Style { get => base.Style; set => base.Style = value; }

    /// <summary>
    /// 不允许设置属性
    /// </summary>
    [XmlIgnore]
    public override HtmlAttributes Attributes { get => base.Attributes; set => base.Attributes = value; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected override void Render(HtmlWriter writer)
    {
        BeforeRender(writer);
        base.Render(writer);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected internal override void RenderOnDesigning(HtmlWriter writer)
    {
        BeforeRender(writer);
        base.RenderOnDesigning(writer);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    private void BeforeRender(HtmlWriter writer)
    {
        int width = Width <= 0 ? 1: Width;
        int height = Height <= 0 ? 1: Height;
        int left = (Left + width) < 0 ? 0 : Left;
        int top = (Top + height) < 0 ? 0 : Top;

        if (IsDesigningControl)
        {
            AddStyle(HtmlStyle.Width, $"{width}px");
            AddStyle(HtmlStyle.Height, $"{height}px");
            AddStyle(HtmlStyle.Left, $"{left}px");
            AddStyle(HtmlStyle.Top, $"{top}px");
            writer.AddAttribute("ea-designid", DesignId.ToString());
            if (LockCoordinate)
            {
                // 锁定坐标：设计器据此禁止拖动
                writer.AddAttribute("ea-lock-coordinate", "true");
            }
        }
        else
        {
            // 运行时用vw方案
            Dashboard dashboard = Parent.As<Dashboard>();
            decimal dashboardWidth = dashboard.Width;
            decimal dashboardHeight = dashboard.Height;
            decimal widthVw = (width * 100m) / dashboardWidth;
            decimal heightVh = (height * 100m) / dashboardHeight;
            decimal leftVw = (left * 100m) / dashboardWidth;
            decimal topVh = (top * 100m) / dashboardHeight;

            AddStyle(HtmlStyle.Width, $"{widthVw}vw");
            AddStyle(HtmlStyle.Height, $"{heightVh}vh");
            AddStyle(HtmlStyle.Left, $"{leftVw}vw");
            AddStyle(HtmlStyle.Top, $"{topVh}vh");
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected override void RenderChildrenOnDesigning(HtmlWriter writer)
    {
        base.RenderChildrenOnDesigning(writer);

        writer.AddAttribute(HtmlAttribute.Class, "resize-handle");
        writer.RenderBeginTag(HtmlTag.Div);
        writer.RenderEndTag();
    }
}
