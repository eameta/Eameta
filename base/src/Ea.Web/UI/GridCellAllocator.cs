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
using System.Diagnostics;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 表格单元格分配器
    /// </summary>
    /// <remarks>默认一行只有一个格子，格子可以跨行跨列。</remarks>
    internal sealed class GridCellAllocator
    {
        private readonly ColumnGroupAllocation[] columnGroups;

        private const int FLAG_UNALLOCATED = 0;
        private const int FLAG_ALLOCATED = Int32.MaxValue;

        /// <summary>
        /// 表格单元格分配器
        /// </summary>
        /// <param name="columnCount"></param>
        /// <param name="columns"></param>
        internal GridCellAllocator(int columnCount, IEnumerable<TableColumn> columns)
        {
            Debug.AssertIsNotNull(columns);

            columnGroups = new ColumnGroupAllocation[columnCount];
            int index = 0;
            ColumnGroupAllocation previous = null;
            foreach(TableColumn column in columns)
            {
                ColumnGroupAllocation columnGroup = new ColumnGroupAllocation(index, column.GetColumnColspan());
                columnGroups[index++] = columnGroup;

                if (previous != null)
                {
                    columnGroup.Previous = previous;
                    previous.Next = columnGroup;
                }
                previous = columnGroup;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="rowIndex"></param>
        /// <param name="columnGroupIndex"></param>
        /// <param name="cellContainer"></param>
        /// <returns>是否还需要继续呈现（即还有格子未呈现）</returns>
        public bool Render(HtmlWriter writer, int rowIndex, int columnGroupIndex, TableCellContainer cellContainer)
        {
            ColumnGroupAllocation columnGroupAllocation = columnGroups[columnGroupIndex];
            if(!columnGroupAllocation.Prepare(rowIndex))
            {
                return false;
            }

            // 空
            if (cellContainer.Controls.Count == 0)
            {
                if (cellContainer.IsDesigningControl)
                {
                    writer.AddAttribute(HtmlAttribute.Class, "table-secondary");
                }
                writer.RenderBeginTag(HtmlTag.Td);
                writer.RenderEndTag();
                return false;
            }

            // 开始分配
            int cellIndex = rowIndex + columnGroupAllocation.RowOffset;
            if (cellIndex < cellContainer.Controls.Count)
            {
                TableCell cell = (TableCell) cellContainer.Controls[cellIndex];
                Int32Dimension size = cell.GetSize();
                columnGroupAllocation.Allocate(rowIndex, size);
                cell.RenderControl(writer);
            }

            return cellIndex + 1 < cellContainer.Controls.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void Inspect(HtmlWriter writer)
        {
            foreach(ColumnGroupAllocation columnGroup in columnGroups)
            {
                writer.WriteComment($"[index:{columnGroup.Index}, colspan:{columnGroup.Colspan}, rowoffset:{columnGroup.RowOffset}]");
                writer.WriteComment(columnGroup.Inspect());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class ColumnGroupAllocation
        {
            private readonly int index;
            private readonly int colspan;
            private readonly List<int[]> allocated;
            private int rowOffset;
            private ColumnGroupAllocation previous;
            private ColumnGroupAllocation next;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="index"></param>
            /// <param name="colspan"></param>
            public ColumnGroupAllocation(int index, int colspan)
            {
                this.index = index;
                this.colspan = colspan;
                allocated = new List<int[]>();
            }

            /// <summary>
            /// 
            /// </summary>
            public int Colspan
            {
                get { return colspan; }
            }

            /// <summary>
            /// 
            /// </summary>
            public int Index
            {
                get { return index; }
            }

            /// <summary>
            /// 行偏移（比如前一列有列跨度占用了本列的格子，就会造成行偏移）
            /// </summary>
            public int RowOffset
            {
                get { return rowOffset; }
                set { rowOffset = value; }
            }

            /// <summary>
            /// 前一列
            /// </summary>
            public ColumnGroupAllocation Previous
            {
                get { return previous; }
                set { previous = value; }
            }

            /// <summary>
            /// 后一列
            /// </summary>
            public ColumnGroupAllocation Next
            {
                get { return next; }
                set { next = value; }
            }

            /// <summary>
            /// 准备好用于分配的空间，如果不可分配，则返回假，否则返回真。
            /// </summary>
            /// <param name="rowIndex"></param>
            /// <returns></returns>
            public bool Prepare(int rowIndex)
            {
                if(rowIndex < allocated.Count)
                {
                    int[] currentRow = allocated[rowIndex];
                    for(int colIndex = 0; colIndex < colspan; colIndex++)
                    {
                        if(currentRow[colIndex] != FLAG_UNALLOCATED)
                        {
                            return false;
                        }
                    }
                    return true;
                }

                // 创建新行
                allocated.Add(new int[colspan]);
                return true;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="rowStartIndex"></param>
            /// <param name="size"></param>
            public void Allocate(int rowStartIndex, Int32Dimension size)
            {
                int rowEndIndex = rowStartIndex + size.Height;
                for (int rowIndex = rowStartIndex; rowIndex < rowEndIndex; rowIndex++)
                {
                    int[] rowAllocated = allocated[rowIndex];
                    int colEnd = Math.Min(size.Width, rowAllocated.Length);
                    for (int colIndex = 0; colIndex < colEnd; colIndex++)
                    {
                        rowAllocated[colIndex] = FLAG_ALLOCATED;
                    }
                }

                if (size.Width <= colspan)
                {
                    return;
                }

                // 继续分配到下一列
                if(next == null)
                {
                    throw new EaException("Cannot to next.");
                }

                if (!next.Prepare(rowStartIndex))
                {
                    throw new EaException($"Cannot prepare column {next.index}.");
                }
                next.Allocate(rowStartIndex, size.OffsetWidth(-colspan));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public string Inspect()
            {
                StringBuilder builder = new StringBuilder();
                foreach (int[] row in allocated)
                {
                    foreach(int item in row)
                    {
                        builder.Append(item == 0 ? "□" : "■");
                    }
                    builder.AppendLine();
                }
                return builder.ToString();
            }
        }
    }
}
