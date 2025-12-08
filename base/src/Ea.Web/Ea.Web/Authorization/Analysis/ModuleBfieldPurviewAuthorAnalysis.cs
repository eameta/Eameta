using System;
using System.Collections.Generic;
using System.Text;
using Ea.Authorization;
using Ea.Authorization.Field;
using Ea.Data;
using Ea.Operational;

namespace Ea.Web.Authorization.Analysis;

/// <summary>
/// 字段权限范围查看
/// </summary>
public class ModuleBfieldPurviewAuthorAnalysis : Control
{
    private readonly HtmlDiv container;
    private readonly HtmlLabel bfieldNameLabel;
    private readonly HtmlSpan readCheckBox;
    private readonly HtmlSpan addCheckBox;
    private readonly HtmlSpan modifyCheckBox;

    /// <summary>
    /// 
    /// </summary>
    public ModuleBfieldPurviewAuthorAnalysis()
    {
        container = new HtmlDiv().AddCss(FormCssName.FormCheck, FormCssName.FormCheckInline, "ea-authorize-bfield").AppendTo<HtmlDiv>(Controls);
        container.Controls.Add(bfieldNameLabel = Create<HtmlLabel>().AddCss(FormCssName.FormCheckLabel, SpacingCssName.ME3).As<HtmlLabel>());
        container.Controls.Add((readCheckBox = new HtmlSpan()).SetContent("读").AddCss(SpacingCssName.ME3));
        container.Controls.Add((addCheckBox = new HtmlSpan()).SetContent("新增").AddCss(SpacingCssName.ME3));
        container.Controls.Add((modifyCheckBox = new HtmlSpan()).SetContent("修改").AddCss(SpacingCssName.ME3));
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        Module module = DataContext.Get<Module>();
        IRight right = DataContext.Get<IRight>();
        Bfield bfield = DataContext.Get<Bfield>();

        BfieldPurviewTypes bfieldPurviewTypes = right.Check(bfield.Parent.EntityName, bfield.Name);

        SetCss(readCheckBox, (bfieldPurviewTypes & BfieldPurviewTypes.Read) > 0);
        SetCss(addCheckBox, (bfieldPurviewTypes & BfieldPurviewTypes.Add) > 0);
        SetCss(modifyCheckBox, (bfieldPurviewTypes & BfieldPurviewTypes.Modify) > 0);

        bfieldNameLabel.SetContent(bfield.DisplayName.Get(RunningContext));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="span"></param>
    /// <param name="@checked"></param>
    private static void SetCss(HtmlSpan span, bool @checked)
    {
        if (@checked)
        {
            span.AddCss(ColorCssName.TextSuccess);
        }
        else
        {
            span.AddCss(ColorCssName.TextBlack50);
        }
    }
}
