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

using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Command;
using Ea.Web.Properties;
using Ea.Web.UI;

namespace Ea.Web.Data.Maintain;

/// <summary>
/// 
/// </summary>
[GuidAttribute("57109f03-c3d4-4a95-990c-a46fbe5b2086")] //039f1057d4c3954a990ca46fbe5b2086
internal sealed class TableInfoView : AbstractEdataPage
{

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataContextInitialize(DataContext parent, DataContext current)
    {
        base.DataContextInitialize(parent, current);
        TableInfo tableInfo = RunningContext.Actuator<IDao>().GetTableInfo(Bentity.EntityName);
        if (tableInfo == null)
        {
            tableInfo = new TableInfo() { Name = "<未找到表>" };
        }
        current.Set(tableInfo);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataResourceInitialize(DataResource parent, DataResource current)
    {
        base.DataResourceInitialize(parent, current);
        current.Add<TableInfo>();
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();
        PageTitle = GetString<TableInfo>();
        PageSubtitle = Bentity.GetDesigningDisplayName(RunningContext);
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void CreateChildControls()
    {
        CreateHead(Controls, MdiHeadCssName.Default, true);

        HtmlDiv body = CreateBody(Controls);

        OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
        body.Controls.Add(cellPanel);

        cellPanel.CreateFormTitle(GetPropertyString<TableInfo>(nameof(TableInfo.Name)));
        cellPanel.CreateBody(HtmlText.Eval<TableInfo>(nameof(TableInfo.Name)));

        cellPanel.CreateFormTitle(GetPropertyString<TableInfo>(nameof(TableInfo.RowCount)));
        cellPanel.CreateBody(HtmlText.Eval<TableInfo>(nameof(TableInfo.RowCount)));

        cellPanel.CreateFormTitle(GetPropertyString<TableInfo>(nameof(TableInfo.TotalSpace)));
        cellPanel.CreateBody(HtmlText.Func<TableInfo>(tableInfo => Formatter.MemorySize(tableInfo.TotalSpace)));

        cellPanel.CreateFormTitle(GetPropertyString<TableInfo>(nameof(TableInfo.UsedSpace)));
        cellPanel.CreateBody(HtmlText.Func<TableInfo>(tableInfo => Formatter.MemorySize(tableInfo.UsedSpace)));

        cellPanel.CreateFormTitle(GetPropertyString<TableInfo>(nameof(TableInfo.UnusedSpace)));
        cellPanel.CreateBody(HtmlText.Func<TableInfo>(tableInfo => Formatter.MemorySize(tableInfo.UnusedSpace)));
    }
}