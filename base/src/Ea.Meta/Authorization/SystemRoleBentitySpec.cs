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
using Ea.Data.Spec;
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [BentityDescription(EntityTags = new string[] {RoleEntityTag.NAME}, TokenBfield = nameof(NameBfieldName))]
    [XmlSerializable]
    [GuidAttribute("d3d67403-067b-4613-af58-befadc1a7047")] //0374d6d37b061346af58befadc1a7047
    public sealed class SystemRoleBentitySpec: BentitySpec
    {
        /// <summary>
        /// 内置角色名称表
        /// </summary>
        public string EnumBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 内置角色名称表
        /// </summary>
        [EnumBfieldDescription(typeof(SystemRoles))]
        public EnumBfield EnumBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 内置角色表序号字段
        /// </summary>
        public string EntitySnBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 内置角色表序号字段
        /// </summary>
        public EntitySnBfield EntitySnBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 名称字段
        /// </summary>
        public string NameBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 名称字段
        /// </summary>
        [TextBfieldDescription(30)]
        public TextBfield NameBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 可授权字段
        /// </summary>
        public string AuthorizableBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 可授权字段
        /// </summary>
        public BooleanBfield AuthorizableBfield
        {
            get;
            private set;
        }
    }
}

