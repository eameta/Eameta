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

namespace Ea.Web.UI
{
    /// <summary>
    /// 浮动单元格分配器
    /// </summary>
    internal sealed class OneDimCellAllocator
    {
        private readonly int columnCount;
        private readonly List<OneDimCell> cells = new List<OneDimCell>();

        private List<int[]> allocated;
        private OneDimCell[] bindingCellBuffer;
        private int bindingCellBufferLength;
        private int currentRow;
        private int currentCol;

        private const int FLAG_UNALLOCATED = Int32.MinValue;
        private const int FLAG_EMPTY = -1;
        private const int FLAG_ALLOCATED = Int32.MaxValue;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnCount"></param>
        /// <param name="cellCapacity"></param>
        public OneDimCellAllocator(int columnCount, int cellCapacity)
        {
            this.columnCount = columnCount;
            cells = new List<OneDimCell>(cellCapacity);
        }

        /// <summary>
        /// 
        /// </summary>
        public int ColumnCount
        {
            get { return columnCount; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cell"></param>
        internal void Add(OneDimCell cell)
        {
#if DEBUG
            Debug.AssertIsNotNull(cell);
#endif
            cells.Add(cell);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public OneDimCell[][] Allocate()
        {
            allocated = new List<int[]>();
            bindingCellBuffer = new OneDimCell[columnCount];
            bindingCellBufferLength = 0;
            currentRow = currentCol = 0;

            // 逐一分配
            int cellIndex = 0;
            foreach (OneDimCell cell in cells)
            {
                bindingCellBuffer[bindingCellBufferLength++] = cell;
                if (cell.AdjacentType != OneDimCellAdjacentType.BindingNext)
                {
                    // 调用分配
                    AllocateBuffer(cellIndex - bindingCellBufferLength + 1);
                    bindingCellBufferLength = 0;
                }
                cellIndex++;
            }

            if (bindingCellBufferLength > 0)
            {
                AllocateBuffer(cellIndex - bindingCellBufferLength);
            }

            // 返回分配结果
            // (Min, 0) - 空白
            // [0, Max) - 分配的左上格子
            // Max - 分配的除左上角以外的其它格子
            List<OneDimCell[]> results = new List<OneDimCell[]>(allocated.Count);
            for (int rowIndex = 0; rowIndex < allocated.Count; rowIndex++)
            {
                int[] rowValues = allocated[rowIndex];

                OneDimCellEdgePosition rowEdgePosition = (rowIndex == 0 ? OneDimCellEdgePosition.Top : OneDimCellEdgePosition.None);

                List<OneDimCell> rowCells = new List<OneDimCell>(rowValues.Length);
                for (int col = 0; col < rowValues.Length; col++)
                {
                    int value = rowValues[col];
                    OneDimCell cell;
                    if (value >= 0)
                    {
                        // 已分配
                        if (value != Int32.MaxValue)
                        {
                            cell = cells[value];
                        }
                        else
                        {
                            continue;
                        }
                    }
                    else
                    {
                        // 空白
                        cell = OneDimCell.CreateEmpty();
                    }

                    // 设置坐标
                    cell.X = col;
                    cell.Y = rowIndex;

                    // 计算位置
                    OneDimCellEdgePosition cellEdgePosition = rowEdgePosition;
                    if (col == 0)
                    {
                        cellEdgePosition |= OneDimCellEdgePosition.Left;
                    }
                    if (col + cell.Colspan == columnCount)
                    {
                        cellEdgePosition |= OneDimCellEdgePosition.Right;
                    }
                    if (rowIndex + cell.Rowspan == allocated.Count)
                    {
                        cellEdgePosition |= OneDimCellEdgePosition.Bottom;
                    }
                    cell.EdgePosition = cellEdgePosition;
                    rowCells.Add(cell);
                }
                if (rowCells.Count > 0)
                {
                    results.Add(rowCells.ToArray());
                }
            }
            return results.ToArray();
        }

        #region 分配算法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellIndex"></param>
        private void AllocateBuffer(int cellIndex)
        {
            // 确定所需空间大小
            int width = 0, height = 0;
            for (int i = 0; i < bindingCellBufferLength; i++)
            {
                OneDimCell cell = bindingCellBuffer[i];
                width += cell.Colspan;
                height = Math.Max(height, cell.Rowspan);
            }

            // 准备足够的空间，无法达到要求时抛出异常
            PrepareSpace(width, height, bindingCellBuffer[0].IsFirstColumn);

            // 填充空间
            for (int i = 0; i < bindingCellBufferLength; i++)
            {
                OneDimCell cell = bindingCellBuffer[i];
                // 填充空间，并移动当前指针
                Fill(cellIndex + i, cell.Colspan, cell.Rowspan);
            }

            // 处理此后断行
            if (bindingCellBuffer[bindingCellBufferLength - 1].AdjacentType == OneDimCellAdjacentType.BreakLine)
            {
                int moveOffset = columnCount - currentCol;
                if (moveOffset > 0)
                {
                    MoveNext(moveOffset);
                }
            }
        }

        /// <summary>
        /// 准备足够的空间用于分配
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="isFirstColumn"></param>
        private void PrepareSpace(int width, int height, bool isFirstColumn)
        {
            // 检查要求分配的空间是否超过可分配的最大宽度
            if (width > columnCount)
            {
                throw new OneDimCellOverflowException(width);
            }

            if (isFirstColumn)
            {
                MoveToFirstColumn(false);
            }

            while (true)
            {
                // 确保当前行已初始化
                if (currentRow >= allocated.Count)
                {
                    CreateRows(currentRow - allocated.Count + 1);
                }

                int availableWidth = GetMaxWidth();
                if (availableWidth >= width)
                {
                    // 找到符合要求的宽度空间
                    break;
                }

                // 未找到符合要求的宽度空间，将当前空间填充为空白，并移动到下一个空间继续查找
                if (isFirstColumn)
                {
                    MoveToFirstColumn(true);
                }
                else
                {
                    MoveNext(availableWidth);
                }
            }

            // 确保高度空间符合要求
            int heightOffset = currentRow + height - allocated.Count;
            if (heightOffset > 0)
            {
                CreateRows(heightOffset);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="count"></param>
        private void CreateRows(int count)
        {
            for (int i = 0; i < count; i++)
            {
                int[] row = new int[columnCount];
                for (int j = 0; j < columnCount; j++)
                {
                    row[j] = FLAG_UNALLOCATED;
                }
                allocated.Add(row);
            }
        }

        /// <summary>
        /// 获取当前位置的最大可用宽度
        /// </summary>
        /// <returns></returns>
        private int GetMaxWidth()
        {
            int width = 0;
            int col = currentCol;
            int[] rowAllocated = allocated[currentRow];

            while (col < columnCount && rowAllocated[col] == FLAG_UNALLOCATED)
            {
                width++;
                col++;
            }

            return width;
        }

        /// <summary>
        /// 确保当前指向第一列
        /// </summary>
        /// <param name="forceMove"></param>
        private void MoveToFirstColumn(bool forceMove)
        {
            if(forceMove)
            {
                MoveNext(columnCount - currentCol);
            }
            while (currentCol > 0)
            {
                MoveNext(columnCount - currentCol);
            }
        }

        /// <summary>
        /// 移动指定距离，并采用空白进行填充
        /// </summary>
        /// <param name="length"></param>
        private void MoveNext(int length)
        {
            int[] rowAllocated = allocated[currentRow];
            for (int i = 0; i < length; i++)
            {
                // 有可能之间的有些格子已经被分配了。
                // 比如：当前格子需要位于首列时，需要跳过当前位置的余下列，这时跳过的格子可能已经被分配了。
                if (rowAllocated[i] == FLAG_UNALLOCATED)
                {
                    rowAllocated[i] = FLAG_EMPTY;
                }
            }

            // 位移指定距离
            currentCol += length;
            // 判断是否切换到下一行
            if (currentCol >= columnCount)
            {
                currentCol = 0;
                currentRow++;
            }

            // 位移，直到指向未分配格为止
            while (currentRow < allocated.Count && allocated[currentRow][currentCol] != FLAG_UNALLOCATED)
            {
                currentCol++;
                if (currentCol >= columnCount)
                {
                    currentCol = 0;
                    currentRow++;
                }
            }
        }

        /// <summary>
        /// 填充空间
        /// </summary>
        /// <param name="cellIndex"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        private void Fill(int cellIndex, int width, int height)
        {
            for (int heightOffset = 0; heightOffset < height; heightOffset++)
            {
                int[] row = allocated[currentRow + heightOffset];
                for (int widthOffset = 0; widthOffset < width; widthOffset++)
                {
                    Debug.Assert(currentCol + widthOffset < row.Length);
                    row[currentCol + widthOffset] = FLAG_ALLOCATED;
                }
            }
            allocated[currentRow][currentCol] = cellIndex;

            currentCol += width;
        }

        #endregion
    }
}