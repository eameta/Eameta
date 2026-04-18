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
    [GuidAttribute("964e7803-1b19-46eb-84e7-737ae0420c57")] //03784e96191beb4684e7737ae0420c57
    public sealed class JsonBuildingArrayNode: JsonBuildingNode
    {
        /// <summary>
        /// 
        /// </summary>
        public override sealed JsonBuildingNodeType NodeType => JsonBuildingNodeType.Array;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetNodeValueDisplayName()
        {
            return "[ ... ]";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return base.InnerGetDesigningDisplayName(runningContext) + Property;
        }
    }
}
