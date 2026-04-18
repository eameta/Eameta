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
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Field;
using Ea.Data.Primitive;
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(Bentity), typeof(Entity))]
    [XmlSerializable]
    [GuidAttribute("e0576d03-3e8f-47b5-b18a-d4c1e8c634ee")] //036d57e08f3eb547b18ad4c1e8c634ee
    public sealed class RoleRightBentitySpec : BentitySpec
    {
        private string roleBfieldName;
        private string contentBfieldName;

        private BiciteBfield roleBfield;
        private LongTextBfield contentBfield;

        /// <summary>
        /// 权限角色字段
        /// </summary>
        public string RoleBfieldName
        {
            get { return roleBfieldName; }
            set { roleBfieldName = value; }
        }

        /// <summary>
        /// 权限角色字段
        /// </summary>
        [XmlIgnore]
        [BiciteBfieldDescription(RoleEntityTag.NAME, DeletingMode = CiteDeletingMode.Cascading)]
        public BiciteBfield RoleBfield
        {
            get { return roleBfield; }
            private set { roleBfield = value; }
        }

        /// <summary>
        /// 权限内容字段
        /// </summary>
        public string ContentBfieldName
        {
            get { return contentBfieldName; }
            set { contentBfieldName = value; }
        }

        /// <summary>
        /// 权限内容字段
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(9999999)]
        public LongTextBfield ContentBfield
        {
            get { return contentBfield; }
            private set { contentBfield = value; }
        }
    }
}

