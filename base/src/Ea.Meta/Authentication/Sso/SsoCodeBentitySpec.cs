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
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Field;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authentication.Sso
{
    /// <summary>
    /// 单点登录码表规格
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("5c3c9303-c44e-4be9-8b2b-d8da762fdb47")] //03933c5c4ec4e94b8b2bd8da762fdb47
    public sealed class SsoCodeBentitySpec : BentitySpec
    {
        /// <summary>
        /// 
        /// </summary>
        public string ClientBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [SiciteBfieldDescription(typeof(SsoClientBentitySpec), IsEmptiable = false)]
        public SiciteBfield ClientBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string IdentityBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [SiciteBfieldDescription(typeof(IdentityBentitySpec), IsEmptiable = false)]
        public SiciteBfield IdentityBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 有效期
        /// </summary>
        public string ExpiryTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [DateTimeBfieldDescription(DateTimePrecise.Second, IsEmptiable = false)]
        public DateTimeOffsetLowBfield ExpiryTimeBfield
        {
            get;
            private set;
        }
    }
}
