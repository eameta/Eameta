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
using Ea.UI;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Child)]
    [XmlSerializable]
    [GuidAttribute("d7d57403-0c20-4a0d-beba-7e9af83747f3")] //0374d5d7200c0d4abeba7e9af83747f3
    public sealed class ChildBfield: AbstractChildBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public override Grid12Colspan DefaultWidth
        {
            get { return Grid12Colspan.Full; }
        }
    }
}
