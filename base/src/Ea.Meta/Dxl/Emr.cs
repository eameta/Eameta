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

using Ea.Data;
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
    /// API变更结果
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("1c977603-ffec-40f4-a971-be21cc0ad445")] //0376971cecfff440a971be21cc0ad445
    public sealed class Emr
    {
        /// <summary>
        /// 数据标识
        /// </summary>
        public Comb DataId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Emrs Follows
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public DataItemResource CreateDataItemResource(string key, Bentity bentity)
        {
            return DataItemResource.Create<Edata>(false, Comb.Empty, key).AddSpecs(bentity.ToSpecs());
        }
    }
}
