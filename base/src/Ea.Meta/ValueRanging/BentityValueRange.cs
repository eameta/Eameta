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

namespace Ea.ValueRanging
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("25816e03-56a0-4647-8829-15cd9cde6b9f")] //036e8125a0564746882915cd9cde6b9f
    public sealed class BentityValueRange: ValueRange
    {
        /// <summary>
        /// 初始值
        /// </summary>
        public string Initial
        {
            get;
            set;
        }

        /// <summary>
        /// 可选类型获取器类型，实现<see cref="IBentityValueRangeBentityGetter"/>。
        /// </summary>
        public Type GetterType
        {
            get;
            set;
        }
    }
}
