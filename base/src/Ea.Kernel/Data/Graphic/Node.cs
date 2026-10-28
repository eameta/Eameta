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

namespace Ea.Data.Graphic
{
    /// <summary>
    /// 节点
    /// </summary>
    public sealed class Node<KEY>
    {
        private readonly KEY key;
        private readonly object data;
        private readonly bool isFixed;

        /// <summary>
        /// 节点
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        public Node(KEY key, object data): this(key, data, false)
        {
        }

        /// <summary>
        /// 节点
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="isFixed"></param>
        public Node( KEY key, object data, bool isFixed )
        {
            this.key = key;
            this.data = data;
            this.isFixed = isFixed;
        }

        /// <summary>
        /// 标识
        /// </summary>
        public KEY Key
        {
            get { return key; }
        }

        /// <summary>
        /// 数据
        /// </summary>
        public object Data
        {
            get { return data; }
        }

        /// <summary>
        /// 是否固定（即在计算独立节点时将本节点视为非独立节点）
        /// </summary>
        public bool IsFixed
        {
            get { return isFixed; }
        }
    }
}
