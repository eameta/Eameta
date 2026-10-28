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
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Cite)]
    [XmlSerializable]
    [GuidAttribute("9ad77403-7e4d-4abd-a0ad-0b41b12ec461")] //0374d79a4d7ebd4aa0ad0b41b12ec461
    public sealed class SiciteBfield : AbstractSiciteBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public SiciteBfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entitySiciteName"></param>
        public SiciteBfield(string name, string entitySiciteName)
        {
            Name = name;
            EntityCiteName = entitySiciteName;
        }
    }
}
