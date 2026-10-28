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
    /// 电子邮件地址字段
    /// </summary>
    [Bfield(BfieldCategory.Normal)]
    [ViewCreation(typeof(StringType), Length = INITIAL_LENGTH)]
    [XmlSerializable]
    [GuidAttribute("8ada6c03-0a43-4898-9594-013a6591ea45")] //036cda8a430a98489594013a6591ea45
    public sealed class EmailBfield : AbstractTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public const int EMAIL_MAX_LENGTH = 254;
        /// <summary>
        /// 
        /// </summary>
        public const int MIN_LENGTH = 6;
        /// <summary>
        /// 
        /// </summary>
        public const int INITIAL_LENGTH = 64;

    }
}
