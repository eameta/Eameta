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
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// IP字段（文本型）
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(StringType), Length = MAX_LENGTH)]
    [XmlSerializable]
    [GuidAttribute("03e17803-3052-46a3-aa03-099ac300a42e")] //0378e1035230a346aa03099ac300a42e
    public sealed class IpBfield : AbstractTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public new const int MAX_LENGTH = 39;

        /// <summary>
        /// 
        /// </summary>
        public const int MIN_LENGTH = 3;
    }
}
