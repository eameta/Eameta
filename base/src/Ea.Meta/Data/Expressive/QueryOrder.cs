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

using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("7f667f03-f0b7-4ea9-b776-9bf6b58ddd8e")] //037f667fb7f0a94eb7769bf6b58ddd8e
    public sealed class QueryOrder
    {
        private int ordinal;
        private bool fixOrdinal;

        /// <summary>
        /// 
        /// </summary>
        public Order Order
        {
            get;
            set;
        }

        /// <summary>
        /// 序数词，表示顺序，但不是索引
        /// </summary>
        public int Ordinal
        {
            get => ordinal;
            set
            {
                if (fixOrdinal)
                {
                    throw new NotSupportedException("Cannot change ordinal.");
                }
                ordinal = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void FixOrdinal()
        {
            fixOrdinal = true;
        }
    }
}
