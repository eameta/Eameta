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
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ffd67403-43e2-4a8e-b58c-f63a324eb31c")] //0374d6ffe2438e4ab58cf63a324eb31c
    public sealed class IslandInstructions
    {
        private IslandCreateInstructionCollection creates;
        private IslandModifyInstructionCollection modifies;
        private IslandDeleteInstructionCollection deletes;
        private IslandReorderInstructionCollection reorders;
        private IslandCalcInstructionCollection calcs;

        /// <summary>
        /// 
        /// </summary>
        public IslandCreateInstructionCollection Creates
        {
            get { return creates ??= new IslandCreateInstructionCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public IslandModifyInstructionCollection Modifies
        {
            get { return modifies ??= new IslandModifyInstructionCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public IslandDeleteInstructionCollection Deletes
        {
            get { return deletes ??= new IslandDeleteInstructionCollection(); }
        }

        /// <summary>
        /// 
        /// </summary> 
        public IslandReorderInstructionCollection Reorders
        {
            get { return reorders ??= new IslandReorderInstructionCollection(); }
        }

        /// <summary>
        /// 
        /// </summary> 
        public IslandCalcInstructionCollection Calcs
        {
            get { return calcs ??= new IslandCalcInstructionCollection(); }
        }
    }
}
