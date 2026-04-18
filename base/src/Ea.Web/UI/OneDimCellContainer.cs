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
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class OneDimCellContainer: Control
    {
        private readonly HtmlTablePart part;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="part"></param>
        internal OneDimCellContainer(HtmlTablePart part)
        {
            this.part = part;
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlTablePart Part
        {
            get { return part; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            OneDimCell[][] matrix;
            OneDimCellPanel panel = (OneDimCellPanel) Parent;

            int columnCount = panel.ColumnCount;
            while(true)
            {
                try
                {
                    OneDimCellAllocator allocator = new OneDimCellAllocator(columnCount, Controls.Count);
                    foreach(OneDimCell cell in Controls)
                    {
                        allocator.Add(cell);
                    }
                    matrix = allocator.Allocate();
                    break;
                }
                catch(OneDimCellOverflowException ex)
                {
                    columnCount = ex.Expected;
                }
            }

            if (matrix.Length == 0)
            {
                return;
            }

            writer.RenderBeginTag(part == HtmlTablePart.Body ? HtmlTag.Tbody : (part == HtmlTablePart.Head ? HtmlTag.Thead : HtmlTag.Tfoot));
            int[] gridColumns = panel.GridColumns != null && panel.GridColumns.Length > 0 ? panel.GridColumns : null;
            string[] normalColumns = gridColumns == null ? (panel.Columns ?? "30%,70%").Split(',') : null;
            foreach(OneDimCell[] rowCells in matrix)
            {
                writer.AddAttribute(HtmlAttribute.Class, "cell-row");
                writer.RenderBeginTag(HtmlTag.Div);

                foreach(OneDimCell cell in rowCells)
                {
                    cell.CssName.Add(LayoutCssName.ColMd);

                    if (cell.IsEmpty)
                    {
                        // 不能直接呈现空格子，因为空格子只是占位，并没有加入到控件集合中
                        writer.AddAttribute(HtmlAttribute.Class, cell.CssName.Execute(RunningContext, cell));
                        writer.RenderBeginTag(HtmlTag.Div);
                        writer.RenderEndTag();
                    }
                    else
                    {
                        cell.RenderControl(writer);
                    }
                }

                writer.RenderEndTag();
            }

            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gridColumns"></param>
        /// <param name="cell"></param>
        /// <returns></returns>
        private static int GetSpan(int[] gridColumns, OneDimCell cell)
        {
            int start = cell.X;
            int span = 0;
            for(int i = 0; i < cell.Colspan; i++)
            {
                span += gridColumns[start + i];
            }
            return span;
        }
    }
}
