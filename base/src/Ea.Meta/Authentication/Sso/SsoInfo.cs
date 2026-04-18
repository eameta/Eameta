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

namespace Ea.Authentication.Sso
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("27469303-c2cb-48f0-b23b-f51b4ceb68c6")] //03934627cbc2f048b23bf51b4ceb68c6
    public sealed class SsoInfo
    {
        /// <summary>
        /// Identity
        /// </summary>
        public Comb IdentityId
        {
            get;
            set;
        }

        /// <summary>
        /// Logable
        /// </summary>
        public Comb LoginableId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string LoginName
        {
            get;
            set;
        }

        /// <summary>
        /// UserKey
        /// </summary>
        public DataKey UserKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SsoId
        {
            get;
            set;
        }
    }
}
