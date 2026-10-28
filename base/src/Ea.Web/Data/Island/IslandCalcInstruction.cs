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
using Ea.Data;
using Ea.Expressive;
using Ea.Json;
using Ea.Security;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 数据岛计算估值指令
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8e028b03-dfcf-4201-9122-5efcb177f0e0")] //038b028ecfdf014291225efcb177f0e0
    public sealed class IslandCalcInstruction
    {
        IslandCalcMap map;

        /// <summary>
        /// 数据映射
        /// </summary>
        public IslandCalcMap Map
        {
            get => map ??= new IslandCalcMap();
        }

        /// <summary>
        /// 简单映射的数据标识
        /// </summary>
        public DataKey DataKey
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Key
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string EnsureKey(Kernel kernel)
        {
            if (Key != null)
            {
                return Key;
            }

            StringBuilder mapBuilder = new StringBuilder();
            foreach (IslandCalcMapItem mapItem in Map)
            {
                mapBuilder.AppendLine(XmlUtil.Serialize(kernel, mapItem));
            }
            string mapHash = HashUtil.Compute(HashType.Md5, BinaryFormatType.Base64, mapBuilder.ToString());

            return Key = $"{Expression}|{mapHash}";
        }
    }
}
