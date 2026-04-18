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

using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 动态可编辑性
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b0627603-9670-4546-98a3-86e0e9ba24a7")] //037662b07096464598a386e0e9ba24a7
    public class IslandBentityDynamicEditing
    {
        /// <summary>
        /// 
        /// </summary>
        public int EntitySn
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb DataId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JsonDictionary Items
        {
            get;
            set;
        } = new JsonDictionary();
    }
}
