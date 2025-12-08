using Ea.Authorization;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Authorization.Analysis;

/// <summary>
/// 
/// </summary>
internal sealed class ModuleAuthorAnalysis: Control, INamingContainer
{
    /// <summary>
    /// 
    /// </summary>
    public ModuleAuthorAnalysis() : base(DataResourceCreatingType.InheritClearMulti)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataContextInitialize(DataContext parent, DataContext current)
    {
        Module module = parent.Get<Module>();
        current.Set(Service<IPurviewPointService>().GetTreeByModule(module.Id));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataResourceInitialize(DataResource parent, DataResource current)
    {
        current.Add<PurviewPoint>();
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        EnsureChildControls();

        Module module = DataContext.Get<Module>();
        IRight right = DataContext.Get<IRight>();
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void CreateChildControls()
    {
        UlTreeView treeView = new UlTreeView();
        treeView.AddCss(UlTreeViewCssName.Normal);
        treeView.Toggleable = false;
        treeView.IgnoreRoot = true;
        treeView.TreeDataType = typeof(PurviewPoint);
        treeView.ItemGroupCreate += ItemGroupCreate;
        Controls.Add(treeView);

        Controls.Add(new ModuleOperationsAuthorAnalysis());
        Controls.Add(new ModuleBentityPurviewsAuthorAnalysis());
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="container"></param>
    /// <param name="groupIndex"></param>
    void ItemGroupCreate(ControlCollection container, int groupIndex)
    {
        TreeViewItem repeaterItem = new TreeViewItem(groupIndex);
        container.Add(repeaterItem);
        new HtmlSpan()
            .AddDataBinding((dataContext, control) =>
            {
                HtmlSpan span = control.As<HtmlSpan>();
                PurviewPoint purviewPoint = dataContext.Get<PurviewPoint>();
                IRight right = dataContext.Get<IRight>();
                span.SetContent(purviewPoint.DisplayName.Get(control.RunningContext));
                if (right.Check(purviewPoint.Id))
                {
                    span.AddCss(ColorCssName.TextSuccess);
                }
                else
                {
                    span.AddCss(ColorCssName.TextBlack50);
                }
            })
            .AppendTo(repeaterItem.Controls);
    }
}
