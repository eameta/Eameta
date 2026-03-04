using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class FlowCellContainer: Control
    {
        private readonly HtmlTablePart part;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="part"></param>
        internal FlowCellContainer(HtmlTablePart part)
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
            FlowCell[][] matrix;
            FlowCellPanel panel = (FlowCellPanel) Parent;

            int columnCount = panel.ColumnCount;
            while(true)
            {
                try
                {
                    FlowCellAllocator allocator = new FlowCellAllocator(columnCount, Controls.Count);
                    foreach(FlowCell cell in Controls)
                    {
                        allocator.Add(cell);
                    }
                    matrix = allocator.Allocate();
                    break;
                }
                catch(FlowCellOverflowException ex)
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
            foreach(FlowCell[] rowCells in matrix)
            {
                writer.RenderBeginTag(HtmlTag.Tr);

                foreach(FlowCell cell in rowCells)
                {
                    if (gridColumns != null)
                    {
                        cell.CssName.Add(string.Concat("span", GetSpan(gridColumns, cell)));
                    }
                    else
                    {
                        //
                    }

                    if (cell.IsEmpty)
                    {
                        // 不能直接呈现空格子，因为空格子只是占位，并没有加入到控件集合中
                        writer.AddAttribute(HtmlAttribute.Class, cell.CssName.Execute(RunningContext, cell));
                        writer.RenderBeginTag(HtmlTag.Td);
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
        private static int GetSpan(int[] gridColumns, FlowCell cell)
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
