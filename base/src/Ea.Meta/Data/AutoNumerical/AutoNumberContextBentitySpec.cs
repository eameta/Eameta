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
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Data.Field;
using Ea.Xml;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 自动编号上下文规格描述
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("b4127003-f244-48c2-82c7-9c9a9efdf37c")] //037012b444f2c24882c79c9a9efdf37c
    public sealed class AutoNumberContextBentitySpec : BentitySpec
    {
        /// <summary>
        /// 自动编号模型Id字段
        /// </summary>
        public string AutoNumberBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 自动编号模型Id字段
        /// </summary>
        public CombBfield AutoNumberBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 计数参考字段
        /// </summary>
        public string CountingReferenceBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 计数参考字段
        /// </summary>
        [TextBfieldDescription(50)]
        public TextBfield CountingReferenceBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 参考时间字段
        /// </summary>
        public string ReferenceTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 参考时间字段
        /// </summary>
        [DateTimeBfieldDescription(DateTimePrecise.Second)]
        public DateTimeBfield ReferenceTimeBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 计数字段
        /// </summary>
        public string CountingBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 计数字段
        /// </summary>
        public Int64Bfield CountingBfield
        {
            get;
            private set;
        }
    }
}
