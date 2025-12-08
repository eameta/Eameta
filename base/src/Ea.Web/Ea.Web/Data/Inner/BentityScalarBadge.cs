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
