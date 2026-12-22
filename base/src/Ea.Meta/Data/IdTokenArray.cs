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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("985d9103-a2ab-47f8-9732-acf59a945e8f")] //03915d98aba2f8479732acf59a945e8f
    public sealed class IdTokenArray: BatchDataArray<IdToken, Comb>
    {
        /// <summary>
        /// 是否存在下一页
        /// </summary>
        public bool HasNext
        {
            get;
            set;
        }

        /// <summary>
        /// 本批次起始偏移（已加载条数）
        /// </summary>
        public int Offset
        {
            get;
            set;
        }

        /// <summary>
        /// 上一批次起始偏移（已加载条数）
        /// </summary>
        public int PreviousOffset
        {
            get;
            set;
        }

        /// <summary>
        /// 下一批次起始偏移（已加载条数）
        /// </summary>
        public int NextOffset
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IdToken[] Items
        {
            get { return base.Items; }
            set { base.Items = value; }
        }
    }
}
