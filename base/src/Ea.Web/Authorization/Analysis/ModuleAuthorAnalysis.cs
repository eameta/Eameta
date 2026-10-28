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
                    span.AddCss(ColorCssName.TextSuccess, TextCssName.FontWeightBold);
                }
                else
                {
                    span.AddCss(ColorCssName.TextBody, ColorCssName.TextOpacity25);
                }
            })
            .AppendTo(repeaterItem.Controls);
    }
}
