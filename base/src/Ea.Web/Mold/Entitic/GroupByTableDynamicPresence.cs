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

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Grouping;
using Ea.Web.Data.Field;
using Ea.Web.Data.Grouping;
using Ea.Web.Expressive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("123e8003-ff58-4575-8c36-da56405d0f76")] //03803e1258ff75458c36da56405d0f76
    sealed class GroupByTableDynamicPresence : AbstractDynamicPresence<Table>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, Table root)
        {
            GroupBy groupBy = parent.DataResource.MultiItems.Get<Edata>(String.Empty).GetSpec<GroupBy>();

            Kernel kernel = runningContext.Kernel;
            Bentity bentity = groupBy.Bentity;
            string entityName = bentity.EntityName;

            root.AddCss(TableCssName.Table, TableCssName.TableBordered, TableCssName.TableHover, TableCssName.GroupBy);

            foreach(GroupByColumn column in groupBy.Columns)
            {
                CreateColumn(runningContext, designing, column, root);
            }

            foreach(GroupByValue value in groupBy.Values)
            {
                CreateColumn(runningContext, designing, value, root);
            }
        }

        #region 分组列

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="groupByColumn"></param>
        /// <param name="table"></param>
        private void CreateColumn(IRunningContext runningContext, bool designing, GroupByColumn groupByColumn, Table table)
        {
            TableColumn column = new TableColumn();

            GroupBySectionOrderToggler orderToggler = new GroupBySectionOrderToggler(groupByColumn)
                .AddCss(OrderTogglerCssName.Normal)
                .As<GroupBySectionOrderToggler>();
            new GroupBySectionDisplayNameText(groupByColumn)
                .AppendTo(orderToggler.Controls);
            CreateCell<TableCell>(runningContext, groupByColumn)
                .Append(orderToggler)
                .AppendTo(column.Head);

            // 表体
            if (designing)
            {
                // 设计时
                CreateContentCell(runningContext, -1, column.Body, groupByColumn);
            }
            else
            {
                // 运行时
                column.BodyGroupCreate +=
                    delegate (IRunningContext rc, int groupIndex, ControlCollection container)
                    {
                        CreateContentCell(runningContext, groupIndex, container, groupByColumn);
                    };
            }

            // 表脚
            if (groupByColumn.Parent.EnableTotal)
            {
                CreateContentCell(runningContext, -1, column.Foot, groupByColumn);
            }

            column.AppendTo(table.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="groupIndex"></param>
        /// <param name="container"></param>
        /// <param name="groupByColumn"></param>
        private void CreateContentCell(IRunningContext runningContext, int groupIndex, ControlCollection container, GroupByColumn groupByColumn)
        {
            TableGroupByColumnCell tableCell = CreateCell<TableGroupByColumnCell>(runningContext, groupByColumn)
                .SetGroupIndex(groupIndex)
                .AppendTo<TableGroupByColumnCell>(container);
            tableCell.ColumnId = groupByColumn.Id;

            Control control;
            if (groupByColumn is GroupByBfieldColumn bfieldColumn)
            {
                BfieldText bfieldText = new BfieldText(bfieldColumn.Bfield);
                bfieldText.JoinPrefix = bfieldColumn.JoinPrefix;
                control = bfieldText;
            }
            else
            {
                control = new HtmlText();
                ((HtmlText)control).Value = groupByColumn.GetDesigningDisplayName(runningContext);
            }

            tableCell.Append(control);
        }

        #endregion

        #region 值列

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="groupByValue"></param>
        /// <param name="table"></param>
        private void CreateColumn(IRunningContext runningContext, bool designing, GroupByValue groupByValue, Table table)
        {
            TableColumn column = new TableColumn();

            GroupBySectionOrderToggler orderToggler = new GroupBySectionOrderToggler(groupByValue)
                .AddCss(OrderTogglerCssName.Normal)
                .As<GroupBySectionOrderToggler>();
            new GroupBySectionDisplayNameText(groupByValue)
                .AppendTo(orderToggler.Controls);
            CreateCell<TableCell>(runningContext, groupByValue)
                .Append(orderToggler)
                .AppendTo(column.Head);

            // 表体
            if (designing)
            {
                // 设计时
                CreateContentCell(runningContext, -1, column.Body, groupByValue);
            }
            else
            {
                // 运行时
                column.BodyGroupCreate +=
                    delegate (IRunningContext rc, int groupIndex, ControlCollection container)
                    {
                        CreateContentCell(runningContext, groupIndex, container, groupByValue);
                    };
            }

            // 表脚
            if (groupByValue.Parent.EnableTotal)
            {
                CreateContentCell(runningContext, -1, column.Foot, groupByValue);
            }

            column.AppendTo(table.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="groupIndex"></param>
        /// <param name="container"></param>
        /// <param name="groupByValue"></param>
        private void CreateContentCell(IRunningContext runningContext, int groupIndex, ControlCollection container, GroupByValue groupByValue)
        {
            TableCell tableCell = CreateCell<TableCell>(runningContext, groupByValue).SetGroupIndex(groupIndex).AppendTo<TableCell>(container);
            GroupByValueView control = new GroupByValueView(groupByValue);
            tableCell.Append(control);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="section"></param>
        /// <returns></returns>
        private T CreateCell<T>(IRunningContext runningContext, AbstractGroupBySection section) where T: TableCell, new()
        {
            return new T().SetTextAlign(section.TextAlign).As<T>();
        }
    }
}
