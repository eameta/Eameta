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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 数据岛调整顺序指令
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("3f7f8903-345f-481c-9fda-5f3f7ae0e66a")] //03897f3f5f341c489fda5f3f7ae0e66a
    public sealed class IslandReorderInstruction
    {
        /// <summary>
        /// 对应实体表编号
        /// </summary>
        public int EntitySn
        {
            get;
            set;
        }

        /// <summary>
        /// 调整后的数据顺序
        /// </summary>
        public List<Comb> Ids
        {
            get;
        } = new List<Comb>();
    }
}
