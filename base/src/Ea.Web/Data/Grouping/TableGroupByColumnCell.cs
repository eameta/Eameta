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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Grouping;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    [Children]
    [XmlSerializable]
    [HtmlTag(HtmlTag.Td)]
    [ControlTag(ControlTag.Repeatable)]
    [SpecialParent(typeof (TableColumn), true)]
    [GuidAttribute("7d4e8003-a1d3-4d01-9dab-0ae2c50d9a0d")] //03804e7dd3a1014d9dab0ae2c50d9a0d
    public sealed class TableGroupByColumnCell : TableCell
    {
        private string specialText;

        /// <summary>
        /// 
        /// </summary>
        public Comb ColumnId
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

            Edata data = DataContext.Get<Edata>();
            GroupBy groupBy = DataResource.Items.Get<GroupByResult>(String.Empty).GetSpec<GroupBy>();
            GroupByTypeset typeset = GroupByTypeset.Ensure(groupBy, data);
            GroupByColumn column = groupBy.Columns.Get(ColumnId);
            int rowspan = typeset.GetRowspan(column.Index);

            if (rowspan <= 0)
            {
                Visible = false;
            }
            else if (rowspan > 1)
            {
                Attributes.Add(HtmlAttribute.Rowspan, rowspan.ToString());
                AddCss(VerticalAlignCssName.AlignMiddle);
            }

            if (!typeset.IsSubtotal && !typeset.IsTotal)
            {
                return;
            }

            CUtil.ForEach(Controls, control => control.SetVisible(false));
            Table table = (Table)Parent.Parent.Parent;
            TableRow tr = table.Rows.EnsureRow(GroupIndex);
            
            if (typeset.IsSubtotal && typeset.SubtotalColumnIndex + 1 == column.Index)
            {
                specialText = "小计";
                tr.AddCss(TableCssName.GroupBySubtotal);
                AddCss(TableCssName.GroupBySubtotalTitle);
            }
            else if (typeset.IsTotal && column.Index == 0)
            {
                specialText = "总计";
                tr.AddCss(TableCssName.GroupByTotal);
                AddCss(TableCssName.GroupByTotalTitle);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            if (!String.IsNullOrEmpty(specialText))
            {
                HttpUtil.HtmlEncode(specialText, writer);
            }
            else
            {
                base.RenderChildren(writer);
            }
        }
    }
}