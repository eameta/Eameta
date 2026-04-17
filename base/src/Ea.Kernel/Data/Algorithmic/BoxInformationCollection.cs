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
using System.Collections;
using System.Collections.Generic;

namespace Ea.Data.Algorithmic
{
    /// <summary>
    /// <see cref="BoxInformation"/> 集合
    /// </summary>
    public sealed class BoxInformationCollection : IEnumerable<BoxInformation>
    {
        private int columnCount;
        private List<BoxInformation> rowBuffer = new List<BoxInformation>();
        private List<BoxInformation> infomations = new List<BoxInformation>();

        /// <summary>
        /// <see cref="BoxInformation"/> 集合
        /// </summary>
        /// <param name="columnCount">列数</param>
        internal BoxInformationCollection(int columnCount)
        {
            if (columnCount < 1)
            {
                throw new ArgumentOutOfRangeException("columnCount", columnCount, null);
            }
            this.columnCount = columnCount;
        }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count
        {
            get { return infomations.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public BoxInformation this[int index]
        {
            get { return infomations[index]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="diamondInfo"></param>
        /// <param name="rowIndex"></param>
        /// <param name="columnIndex"></param>
        internal void Add(BoxInformation diamondInfo, int rowIndex, int columnIndex)
        {
            ArgumentValidation.CheckNull("diamondInfo", diamondInfo);

            diamondInfo.Row = rowIndex;
            diamondInfo.Column = columnIndex;

            infomations.Add(diamondInfo);
            rowBuffer.Add(diamondInfo);

            int columnCounter = 0;
            foreach (BoxInformation cellInfomation in rowBuffer)
            {
                columnCounter += cellInfomation.Diamond.Colspan;
            }

            // 同一行的单元格列数之和超出了面板的列数，抛出异常
            if (columnCounter > columnCount)
            {
                throw new BoxAllocateOverflowException(columnCount, columnCounter);
            }

            if (rowBuffer[rowBuffer.Count - 1].Diamond.RowControlling != BoxRowControlling.JoinNext)
            {
                rowBuffer.Clear();
            }
        }

        IEnumerator<BoxInformation> IEnumerable<BoxInformation>.GetEnumerator()
        {
            return infomations.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return infomations.GetEnumerator();
        }
    }
}