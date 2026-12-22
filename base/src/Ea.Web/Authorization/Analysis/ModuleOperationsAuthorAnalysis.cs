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
using Ea.Operational;
using Ea.Web.UI;
using System.Collections.Generic;

namespace Ea.Web.Authorization.Analysis;

/// <summary>
/// 
/// </summary>
internal sealed class ModuleOperationsAuthorAnalysis : Control
{
    /// <summary>
    /// 
    /// </summary>
    public ModuleOperationsAuthorAnalysis()
        : base(DataResourceCreatingType.InheritClearMulti)
    {
        Repeater repeater = new Repeater();
        repeater.ItemGroupCreate += ItemGroupCreate;
        Controls.Add(repeater);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataContextInitialize(DataContext parent, DataContext current)
    {
        base.DataContextInitialize(parent, current);

        Module module = current.Get<Module>();

        List<Operation> operations = CUtil.Filter(Service<IOperationService>().GetOperationsByModule(module.Id),
            delegate(Operation operation) { return operation.IsAuthorizable; });
        operations.Sort(Operation.CreateDesigningDisplayNameComparer<Operation>(RunningContext));
        current.SetMulti<Operation>(string.Empty, operations);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataResourceInitialize(DataResource parent, DataResource current)
    {
        base.DataResourceInitialize(parent, current);
        current.AddMulti<Operation>();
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
        new HtmlSpan()
            .AddDataBinding((dataContext, control) =>
            {
                HtmlSpan span = control.As<HtmlSpan>();
                Operation operation = dataContext.Get<Operation>();
                IRight right = dataContext.Get<IRight>();
                span.SetContent(operation.FullDisplayName.Get(control.RunningContext));
                if (right.Check(operation.Id))
                {
                    span.AddCss(ColorCssName.TextSuccess);
                }
                else
                {
                    span.AddCss(ColorCssName.TextSecondary);
                }
            })
            .AppendTo(repeaterItem.Controls);
    }
}