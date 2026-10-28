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
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2bd27303-7a0a-4574-9693-eb39b72de977")] //0373d22b0a7a74459693eb39b72de977
    public sealed class BentityBfields
    {
        /// <summary>
        /// 是否包含全部
        /// </summary>
        public bool IsIncludeAll
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 指定包括的字段集合
        /// </summary>
        public string[] Includes
        {
            get;
            set;
        }

        /// <summary>
        /// 指定排除的字段集合
        /// </summary>
        public string[] Excludes
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        public bool IsInclude(string bfieldName)
        {
            if (IsIncludeAll)
            {
                return Excludes == null || !Excludes.Any(exclude => exclude == bfieldName);
            }
            else
            {
                return Includes != null && Includes.Any(include => include == bfieldName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        public bool IsDependsOn(string bfieldName)
        {
            return (Includes != null && Includes.Contains(bfieldName))
                || (Excludes != null && Excludes.Contains(bfieldName));
        }
    }
}
