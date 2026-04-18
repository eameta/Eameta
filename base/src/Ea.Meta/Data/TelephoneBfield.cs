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

namespace Ea.Data
{
    /// <summary>
    /// 电话号码字段
    /// </summary>
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("9bd77403-f701-4a56-bf7e-873588611c58")] //0374d79b01f7564abf7e873588611c58
    public sealed class TelephoneBfield : AbstractTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public new const int MAX_LENGTH = 20;

        /// <summary>
        /// 
        /// </summary>
        public const int MIN_LENGTH = 6;
    }
}
