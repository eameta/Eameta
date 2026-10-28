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

using System.Collections;

namespace Ea.Data
{
    /// <summary>
    /// 树型数据应实现的接口
    /// </summary>
    public interface ITree
    {
        /// <summary>
        /// 父节点
        /// </summary>
        ITree Parent { get; }

        /// <summary>
        /// 节点在兄弟节点集合中的顺序数（从0开始，如果不存在就为-1）
        /// </summary>
        /// <returns></returns>
        int GetIndex();

        /// <summary>
        /// 子节点集合
        /// </summary>
        ITreeCollection Children { get; }
    }
}