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
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("f2078b03-d514-44f3-b293-edba223c3302")] //038b07f214d5f344b293edba223c3302
    public sealed class IslandCalcMapItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string SourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Alias
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataKey DataKey
        {
            get;
            set;
        }
    }
}
