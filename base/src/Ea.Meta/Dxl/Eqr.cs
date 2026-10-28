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

using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Dxl
{
    /// <summary>
    /// Api查询结果
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("289d7603-38eb-4f0b-88ea-0772a0ff0285")] //03769d28eb380b4f88ea0772a0ff0285
    public sealed class Eqr
    {
        /// <summary>
        /// 
        /// </summary>
        public Eqr()
        {
            DataTable = new EqrDataTable(this);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(-1)]
        public int Total
        {
            get;
            set;
        } = -1;

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get;
            set;
        }

        /// <summary>
        /// 页码
        /// </summary>
        [XmlIgnoreValue(0)]
        public int PageNumber
        {
            get;
            set;
        }

        /// <summary>
        /// 是否有下一记录
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool HasNext
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string NextKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EqrDataTable DataTable
        {
            get;
        }
    }
}
