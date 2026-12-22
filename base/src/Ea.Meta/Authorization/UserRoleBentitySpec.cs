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
    [BentitySpec(WithoutIdentifier = true)]
    [XmlSerializable]
    [GuidAttribute("a5596d03-16db-4284-9c6f-0c8dac61fc42")] //036d59a5db1684429c6f0c8dac61fc42
    public sealed class UserRoleBentitySpec : BentitySpec
    {
        private UserRoleTransferenceCollection transferences;
        private UserRoleExpansionCollection expansions;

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
        public string RoleBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [BiciteBfieldDescription(RoleEntityTag.NAME, DeletingMode = CiteDeletingMode.Cascading)]
        public BiciteBfield RoleBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 直接角色
        /// </summary>
        public string IsDirectBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [BooleanBfieldDescription]
        public BooleanBfield IsDirectBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public UserRoleTransferenceCollection Transferences
        {
            get { return transferences ??= new UserRoleTransferenceCollection(); }
        }

        /// <summary>
        /// 用户角色膨胀配置集合
        /// </summary>
        public UserRoleExpansionCollection Expansions
        {
            get { return expansions ??= new UserRoleExpansionCollection(); }
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (!IsValid())
            {
                return;
            }

            foreach (UserRoleTransference transference in Transferences)
            {
                transference.Initialize(runningContext);
            }

            foreach (UserRoleExpansion expansion in Expansions)
            {
                expansion.Initialize(runningContext, this);
            }
        }

        #endregion
    }
}

