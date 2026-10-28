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

using Ea.Data.Primitive;
using Ea.Text;
using Ea.Xml;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ViewCreation(typeof(StringType), Length = 60)]
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("9bd77403-2029-42ca-842b-1a27ec9f4de1")] //0374d79b2920ca42842b1a27ec9f4de1
    public sealed class TextBfield : AbstractTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public TextBfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public TextBfield(string name, string entityFieldName)
        {
            Name = name;
            EntityFieldName = entityFieldName;
        }

        /// <summary>
        /// 文本格式
        /// </summary>
        public TextFormatting Formatting
        {
            get;
            set;
        }
    }
}
