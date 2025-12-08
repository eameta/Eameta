using Ea.Authorization;

namespace Ea.Web.Authorization.Analysis.ByUser;

/// <summary>
/// 
/// </summary>
internal sealed class UserModuleGroupAuthorAnalysis: Control, INamingContainer
{
    HtmlText titleText;

    /// <summary>
    /// 
    /// </summary>
    public UserModuleGroupAuthorAnalysis(): base(DataResourceCreatingType.InheritClearMulti)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataContextInitialize(DataContext parent, DataContext current)
    {
        ModuleGroup moduleGroup = parent.Get<ModuleGroup>();
        current.SetMulti(moduleGroup.GetSortedModules(RunningContext));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataResourceInitialize(DataResource parent, DataResource current)
    {
        current.AddMulti<Module>();
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        EnsureChildControls();

        ModuleGroup moduleGroup = DataContext.Get<ModuleGroup>();
        titleText.Value = moduleGroup.DisplayName.Get(RunningContext);

        if (DataContext.CountMulti() == 0)
        {
            Visible = false;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void CreateChildControls()
    {
        HtmlFieldset fieldset = new HtmlFieldset()
            .AddTitle(titleText = new HtmlText())
            .AddCss(FieldsetCssName.Normal)
            .AppendTo<HtmlFieldset>(Controls);

        HtmlDiv row = new HtmlDiv()
            .AddCss(LayoutCssName.Row, LayoutCssName.RowCols5, LayoutCssName.G3)
            .AppendTo<HtmlDiv>(fieldset.Body);

        Repeater repeater = new Repeater();
        row.Controls.Add(repeater);
        repeater.ItemGroupCreate += ItemGroupCreate;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="container"></param>
    /// <param name="groupIndex"></param>
    void ItemGroupCreate(ControlCollection container, int groupIndex)
    {
        RepeaterItem repeaterItem = new RepeaterItem(groupIndex);
        container.Add(repeaterItem);

        new HtmlDiv()
            .AddCss(LayoutCssName.Col)
            .Append(new UserModuleAuthorAnalysis())
            .AppendTo(repeaterItem.Controls);
    }
}
