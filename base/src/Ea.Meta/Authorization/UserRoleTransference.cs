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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 登录账号到角色传递
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("95d77403-a120-4e3f-a576-ad652774f6e1")] //0374d79520a13f4ea576ad652774f6e1
    public sealed class UserRoleTransference
    {
        private JoinSequence roleJoinSequence;
        private EntityIdCite roleCite;

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Entity Entity { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string UserItemName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityItem UserItem
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityIdCite UserCite
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityField UserIdField
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string RoleJoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSequence RoleJoinSequence
        {
            get { return roleJoinSequence; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string RoleCiteName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityIdCite RoleCite
        {
            get { return roleCite; }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityFieldBits ListenFields
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            Entity = entityConfigurator.Get(EntityName);

            UserItem = Entity.GetItem(UserItemName);
            if (UserItem is EntityIdCite cite)
            {
                UserCite = cite;
            }
            else
            {
                UserIdField = (EntityField)UserItem;
            }

            roleJoinSequence = JoinSequence.Parse(entityConfigurator, EntityName, RoleJoinPrefix);
            roleCite = (EntityIdCite)roleJoinSequence.EndEntity.GetItem(RoleCiteName);

            // 侦听字段
            EntityFieldBits fields = new EntityFieldBits(Entity);
            fields.Set(UserItem.Fields, true);

            if (roleJoinSequence.IsEmpty)
            {
                fields.Set(roleCite.Fields, true);
            }
            else
            {
                fields.Set(roleJoinSequence.First.IdCiting.Fields, true);
            }

            ListenFields = fields.AsReadOnly();
        }
    }
}

