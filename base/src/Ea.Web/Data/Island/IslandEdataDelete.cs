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
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ffd67403-2154-4361-aa57-07b191a25f4a")] //0374d6ff54216143aa5707b191a25f4a
    public sealed class IslandEdataDelete
    {
        private int entitySn;
        private Comb dataId;

        /// <summary>
        /// 
        /// </summary>
        public IslandEdataDelete()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        internal IslandEdataDelete(DataKey dataKey)
        {
#if DEBUG
            Debug.AssertIsNotEmpty(dataKey);
#endif
            EntitySn = dataKey.EntitySn;
            DataId = dataKey.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        public int EntitySn
        {
            get { return entitySn; }
            set { entitySn = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb DataId
        {
            get { return dataId; }
            set { dataId = value; }
        }
    }
}
