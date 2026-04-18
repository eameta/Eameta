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
using Ea.Json;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ffd67403-8b96-4b66-bcc2-cb4b39523994")] //0374d6ff968b664bbcc2cb4b39523994
    public sealed class IslandEdataModify
    {
        private JsonDictionary changes;

        /// <summary>
        /// 
        /// </summary>
        public IslandEdataModify()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        internal IslandEdataModify(DataIslandData data)
        {
#if DEBUG
            Debug.AssertIsNotNull(data);
#endif
            EntitySn = data.Sn;
            DataId = data.Id;
            Changes = data.ToJson(false);
        }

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
        public JsonDictionary Changes
        {
            get { return changes ?? (changes = new JsonDictionary()); }
            set { changes = value; }
        }
    }
}
