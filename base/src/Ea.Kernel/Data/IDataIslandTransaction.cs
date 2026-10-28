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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDataIslandTransaction: IDataIsland
    {
        /// <summary>
        /// 底层数据岛
        /// </summary>
        IDataIsland Parent { get; }

        /// <summary>
        /// 是否在本事务中包含
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        bool ContainsInTransaction(DataKey dataKey);

        /// <summary>
        /// 本层是否为空（即无任何变更）
        /// </summary>
        bool IsSelfEmpty { get; }

        /// <summary>
        /// 获取所有发生变化数据
        /// </summary>
        /// <param name="isRecursive"></param>
        /// <returns></returns>
        ICollection<DataIslandData> GetAllChanged(bool isRecursive);

        /// <summary>
        /// 合并到根数据
        /// </summary>
        void MergeToRoot();
    }
}
