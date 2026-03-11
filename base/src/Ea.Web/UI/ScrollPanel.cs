using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[HtmlTag(HtmlTag.Div)]
[ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
[GuidAttribute("048b9d03-b620-4533-a434-d4ddcffa2687")] //039d8b0420b63345a434d4ddcffa2687
public sealed class ScrollPanel: AbstractHtmlContainerElementControl
{
    /// <summary>
    /// 
    /// </summary>
    public ScrollPanel() : base(HtmlTag.Div)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override bool IsShowClientId
    {
        get => true;
        set => base.IsShowClientId = value;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnoreValue(3000)]
    public int Interval
    {
        get;
        set;
    } = 3000;

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        AddAttribute("ea-interval", Interval.ToString());
        Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".eaScrollPanel();"));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
    {
        base.Initialize4NewDesigningImpl(runningContext);
        AddCss(OverflowCssName.OverflowHidden, SizingCssName.H100);
    }
}
