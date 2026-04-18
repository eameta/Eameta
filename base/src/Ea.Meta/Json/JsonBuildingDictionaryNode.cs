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
using System.Threading.Tasks;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("944e7803-8444-4077-a2ef-a7cea75f0ff0")] //03784e9444847740a2efa7cea75f0ff0
    public sealed class JsonBuildingDictionaryNode: JsonBuildingNode
    {
        /// <summary>
        /// 
        /// </summary>
        public override sealed JsonBuildingNodeType NodeType => JsonBuildingNodeType.Dictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetNodeValueDisplayName()
        {
            return "{ ... }";
        }
    }
}
