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

using Ea.Emit;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

namespace Ea.Data.Algorithmic
{
    /// <summary>
    /// 盒子空间分配器
    /// </summary>
    public sealed class BoxAllocator
    {
        #region 私有变量

        // 列数
        private int columnCount;

        // 存放布局信息，为int[]数组的集合
        // 非负数 表示分配空间已分配给数字表示的LayoutCell控件
        // -1 表示该空间未被占用
        // -2 表示已填充空白
        private List<int[]> layouts = new List<int[]>();

        private const int Place_Empty = -1;

        // 当前分配游标的位置（指向第一个可分配格）
        private Point currentPoint = new Point(0, 0);

        // 全部单元布局信息集合
        private BoxInformationCollection diamondInformations;

        // 待分配空间的同行布局单元信息集合
        private ArrayList rowDiamondInfomationBuffer = new ArrayList();

        // 布局状态（打开/关闭）
        private bool status = true;

        private InstantiateConstructorHandler emptyDiamondCreateHandler;

        #endregion

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="columnCount"></param>
        /// <param name="emptyDiamondCreateHandler"></param>
        public BoxAllocator(int columnCount, InstantiateConstructorHandler emptyDiamondCreateHandler)
        {
            this.columnCount = columnCount;
            diamondInformations = new BoxInformationCollection(columnCount);
            this.emptyDiamondCreateHandler = emptyDiamondCreateHandler;
        }

        #endregion

        /// <summary>
        /// 放入一个对象
        /// </summary>
        /// <param name="diamond"></param>
        public void Lay(IBox diamond)
        {
            // 当布局状态关闭时，不进行任何操作
            if (!status)
            {
                return;
            }

            BoxInformation diamondInformation = new BoxInformation(diamond);

            // 处理另起新行的情况
            if (diamondInformation.Diamond.FirstColumn)
            {
                if (rowDiamondInfomationBuffer.Count > 0)
                {
                    AllotRoom();
                }

                // 确保当前游标移动到行头
                EnsureFirstColumn();
            }

            rowDiamondInfomationBuffer.Add(diamondInformation);

            // 当前单元与下一单元无牵连，分配空间
            if (diamondInformation.Diamond.RowControlling != BoxRowControlling.JoinNext)
            {
                AllotRoom();
            }

            // 处理断行
            if (diamondInformation.Diamond.RowControlling == BoxRowControlling.BreakRow)
            {
                // 确保当前游标移动到行头
                EnsureFirstColumn();
            }
        }

        /// <summary>
        /// 打开布局状态
        /// </summary>
        public void Open()
        {
            status = true;
        }

        /// <summary>
        /// 关闭布局状态
        /// </summary>
        public void Close()
        {
            status = false;

            // 将缓冲中的单元写入
            if (rowDiamondInfomationBuffer.Count > 0)
            {
                AllotRoom();
            }

            // 用空白单元填充剩余未分配格子
            for (int y = currentPoint.Y; y < layouts.Count; y++)
            {
                int[] row = layouts[y];
                for (int c = 0; c < columnCount; c++)
                {
                    if (IsEmpty(row[c]))
                    {
                        FillEmptyCell(1);
                    }
                }
            }

            // 计算末行信息
            for (int i = diamondInformations.Count - 1; i >= 0; i--)
            {
                BoxInformation diamondInformation = diamondInformations[i];
                if (diamondInformation.Row + diamondInformation.Diamond.Rowspan == layouts.Count)
                {
                    diamondInformation.Diamond.EdgePosition |= BoxEdgePosition.Bottom;
                }
                else
                {
                    break;
                }
            }
        }

        /// <summary>
        /// 计算之后的单元格集合
        /// </summary>
        public BoxInformationCollection DiamondInformations
        {
            get { return diamondInformations; }
        }

        #region 安排布局的私有方法

        /// <summary>
        /// 为传入的同行布局信息集合分配空间
        /// </summary>
        private void AllotRoom()
        {
            // 计算出所需空间（矩形区域）的大小
            Rect rect;
            int colNum = 0;
            int rowNum = 0;
            foreach (BoxInformation cellInfomation in rowDiamondInfomationBuffer)
            {
                rowNum = (cellInfomation.Diamond.Rowspan > rowNum ? cellInfomation.Diamond.Rowspan : rowNum);
                colNum += cellInfomation.Diamond.Colspan;
            }
            rect = new Rect(rowNum, colNum);

            // 准备空间
            if (rect.ColNum > columnCount)
            {
                throw new BoxAllocateOverflowException(columnCount, rect.ColNum);
            }
            PrepareRoom(rect);

            // 在已准备好的空间中进行填充
            int newRowNum = rect.RowNum - (layouts.Count - currentPoint.Y);
            if (newRowNum > 0)
            {
                NewRow(newRowNum);
            }

            // 逐一为布局单元分配空间
            foreach (BoxInformation cellInfomation in rowDiamondInfomationBuffer)
            {
                PlaceCell(cellInfomation);
            }

            // 清空同行布局单元信息集合
            rowDiamondInfomationBuffer.Clear();
        }

        /// <summary>
        /// 检查当前位置放置的单元是否是本列的第一个单元
        /// </summary>
        /// <returns></returns>
        private bool CheckFirstColumn()
        {
            if (currentPoint.X == 0)
            {
                return true;
            }

            int[] row = layouts[currentPoint.Y];
            for (int c = 0; c < currentPoint.X; c++)
            {
                if (IsCornerAllocated(row[c]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 是否为左上角分配状态
        /// </summary>
        /// <param name="allocateStatus"></param>
        /// <returns></returns>
        private static bool IsCornerAllocated(int allocateStatus)
        {
            return allocateStatus >= 0;
        }

        /// <summary>
        /// 是否为未分配状态
        /// </summary>
        /// <param name="allocateStatus"></param>
        /// <returns></returns>
        private static bool IsEmpty(int allocateStatus)
        {
            return allocateStatus == Place_Empty;
        }

        /// <summary>
        /// 检查当前位置放置的单元是否是本列的最后一个单元
        /// </summary>
        /// <param name="diamondInformation"></param>
        /// <returns></returns>
        private bool CheckLastColumn(BoxInformation diamondInformation)
        {
            if (currentPoint.X + diamondInformation.Diamond.Colspan == columnCount)
            {
                return true;
            }

            int[] row = layouts[currentPoint.Y];
            for (int c = currentPoint.X + diamondInformation.Diamond.Colspan; c < columnCount; c++)
            {
                if (IsEmpty(row[c]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 将单元格放置入布局中
        /// </summary>
        /// <param name="diamondInformation"></param>
        private void PlaceCell(BoxInformation diamondInformation)
        {
            diamondInformation.IsRowStart = CheckFirstColumn();
            diamondInformation.IsRowEnd = CheckLastColumn(diamondInformation);

            diamondInformations.Add(diamondInformation, currentPoint.Y, currentPoint.X);

            if (currentPoint.X == 0)
            {
                diamondInformation.Diamond.EdgePosition |= BoxEdgePosition.Left;
            }
            if ((currentPoint.Y) == 0)
            {
                diamondInformation.Diamond.EdgePosition |= BoxEdgePosition.Top;
            }
            if (currentPoint.X + diamondInformation.Diamond.Colspan == columnCount)
            {
                diamondInformation.Diamond.EdgePosition |= BoxEdgePosition.Right;
            }

            for (int r = 0; r < diamondInformation.Diamond.Rowspan; r++)
            {
                int[] row = layouts[currentPoint.Y + r];
                for (int c = 0; c < diamondInformation.Diamond.Colspan; c++)
                {
                    if (r == 0)
                    {
                        // 标记除左上角格子的占用状态
                        row[currentPoint.X + c] = 0;
                    }
                    else
                    {
                        // 标记除左上角格子其它格子的占用状态
                        // 这样的目的是为了检测出格子是否位于行开始
                        row[currentPoint.X + c] = -2;
                    }
                }
            }

            NextEmpty();
        }

        /// <summary>
        /// 准备布局空间
        /// </summary>
        /// <param name="rect"></param>
        private void PrepareRoom(Rect rect)
        {
            int max = 10000;
            int counter = 0;
            while (true && ((counter++) < max))
            {
                // 处理指向未初始化行的问题
                if (currentPoint.Y == layouts.Count)
                {
                    NewRow(1);
                }

                // 当前最大可用列数
                int maxRoomColNum = GetCurrentMaxRoomColNum();
                if (maxRoomColNum < rect.ColNum)
                {
                    // 移动位置游标n格，并使用空白单元填充跳过的位置
                    FillEmptyCell(maxRoomColNum);
                }
                else
                {
                    break;
                }
            }

            if (counter >= max)
            {
                throw new EaException("");
            }
        }

        /// <summary>
        /// 增加一行未分配空间
        /// </summary>
        private void NewRow(int count)
        {
            for (int i = 0; i < count; i++)
            {
                int[] row = new int[columnCount];
                for (int j = 0; j < row.Length; j++)
                {
                    row[j] = Place_Empty;
                }
                layouts.Add(row);
            }
        }

        /// <summary>
        /// 获取当前位置最大可分配矩形区域的列数
        /// </summary>
        private int GetCurrentMaxRoomColNum()
        {
            int lastEmptyCol = currentPoint.X;
            int[] row = layouts[currentPoint.Y];
            for (int i = currentPoint.X; i < columnCount; i++)
            {
                if (IsEmpty(row[i]))
                {
                    lastEmptyCol = i;
                }
                else
                {
                    break;
                }
            }

            return lastEmptyCol - currentPoint.X + 1;
        }

        /// <summary>
        /// 使用指定数量空白单元填充，直到行末或者遇到下一个已分配格，并将游标拨向下一个未分配格
        /// </summary>
        /// <param name="colNum"></param>
        private void FillEmptyCell(int colNum)
        {
            int[] row = layouts[currentPoint.Y];
            for (int i = 0; i < colNum; i++)
            {
                if (IsEmpty(row[currentPoint.X]))
                {
                    // 分配空白单元
                    PlaceCell(new BoxInformation((IBox)(emptyDiamondCreateHandler != null ? emptyDiamondCreateHandler() : new EmptyBox())));
                }
                else
                {
                    break;
                }

                if (currentPoint.X == 0)
                {
                    break;
                }
            }
        }

        /// <summary>
        /// 将游标拨向下一个未分配格
        /// </summary>
        private void NextEmpty()
        {
            for (int r = currentPoint.Y; r < layouts.Count; r++)
            {
                int[] row = layouts[r];
                for (int c = 0; c < columnCount; c++)
                {
                    if (IsEmpty(row[c]))
                    {
                        currentPoint.X = c;
                        currentPoint.Y = r;
                        return;
                    }
                }
            }

            // 将游标拨向新行
            currentPoint.X = 0;
            currentPoint.Y = layouts.Count;
        }

        /// <summary>
        /// 确保当前游标指向行头
        /// </summary>
        private void EnsureFirstColumn()
        {
            if (currentPoint.X != 0)
            {
                while (true)
                {
                    FillEmptyCell(1);
                    if (currentPoint.X == 0)
                    {
                        break;
                    }
                }
            }
        }

        #endregion

        #region 私有类：布局点阵信息类

        private sealed class Rect
        {
            public int RowNum;
            public int ColNum;

            public Rect(int rowNum, int colNum)
            {
                RowNum = rowNum;
                ColNum = colNum;
            }
        }

        #endregion
    }
}
