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
    /// 放置盒子时发生溢出异常（即空间不够放置该盒子）
    /// </summary>
    [Serializable]
    public class BoxAllocateOverflowException : EaException
    {
        private int actualColumnCount;
        private int requiredColumnCount;

        /// <summary>
        /// 放置盒子时发生溢出异常（即空间不够放置该盒子）
        /// </summary>
        /// <param name="actualColumnCount">实际列数</param>
        /// <param name="requiredColumnCount">需要列数</param>
        public BoxAllocateOverflowException(int actualColumnCount, int requiredColumnCount)
        {
            this.actualColumnCount = actualColumnCount;
            this.requiredColumnCount = requiredColumnCount;
        }

        /// <summary>
        /// 实际面板列数
        /// </summary>
        public int ActualColumnCount
        {
            get { return actualColumnCount; }
        }

        /// <summary>
        /// 需要的面板列数
        /// </summary>
        public int RequiredColumnCount
        {
            get { return requiredColumnCount; }
        }
    }
}