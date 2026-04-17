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

namespace Ea.Data.Algorithmic
{
    /// <summary>
    /// 盒子（方形物体）信息
    /// </summary>
    public sealed class BoxInformation
    {
        private readonly IBox diamond;
        private bool isRowStart;
        private bool isRowEnd;
        private int column;
        private int row;

        /// <summary>
        /// 盒子（方形物体）信息
        /// </summary>
        /// <param name="diamond"></param>
        internal BoxInformation(IBox diamond)
        {
            ArgumentValidation.CheckNull("diamond", diamond);
            this.diamond = diamond;
        }

        /// <summary>
        /// 是否是行开始
        /// </summary>
        public bool IsRowStart
        {
            get { return isRowStart; }
            internal set { isRowStart = value; }
        }

        /// <summary>
        /// 是否是行结束
        /// </summary>
        public bool IsRowEnd
        {
            get { return isRowEnd; }
            internal set { isRowEnd = value; }
        }

        /// <summary>
        /// 盒子（方形物体）
        /// </summary>
        public IBox Diamond
        {
            get { return diamond; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Column
        {
            get { return column; }
            internal set { column = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Row
        {
            get { return row; }
            internal set { row = value; }
        }
    }
}
