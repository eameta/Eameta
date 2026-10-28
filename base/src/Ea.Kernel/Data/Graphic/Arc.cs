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
    /// 连接弧
    /// </summary>
    /// <typeparam name="NKey">节点标识类型</typeparam>
    public sealed class Arc<NKey>
    {
        private NKey from;
        private NKey to;

        /// <summary>
        /// 连接弧
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        public Arc( NKey from, NKey to )
        {
            this.from = from;
            this.to = to;
        }

        /// <summary>
        /// 起始节点（或依赖者）
        /// </summary>
        public NKey From
        {
            get { return from; }
        }

        /// <summary>
        /// 结束节点（或被依赖者）
        /// </summary>
        public NKey To
        {
            get { return to; }
        }
    }
}
