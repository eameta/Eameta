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
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Field;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [BentitySpec]
    [XmlSerializable]
    [GuidAttribute("43a69103-d189-4928-904d-3d5f18a8305f")] //0391a64389d12849904d3d5f18a8305f
    public sealed class UserSystemRoleBentitySpec : BentitySpec
    {
        /// <summary>
        /// 
        /// </summary>
        public string UserBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [BiciteBfieldDescription(UserEntityTag.NAME, DeletingMode = CiteDeletingMode.Cascading)]
        public BiciteBfield UserBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SystemRoleBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [SiciteBfieldDescription(typeof(SystemRoleBentitySpec), IsEmptiable = false)]
        public SiciteBfield SystemRoleBfield
        {
            get;
            private set;
        }
    }
}

