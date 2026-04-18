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
using Ea.Data.Expressive;
using Ea.Xml;

namespace Ea.Organization
{
    /// <summary>
    /// 组织结构归属关系
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("9cd77403-32c6-4de5-8967-d06e9dbce434")] //0374d79cc632e54d8967d06e9dbce434
    public sealed class OrgBelonging
    {
        public const string PROPERTY_FROM = "From";
        public const string PROPERTY_TO = "To";

        private string entityName;
        private string @from;
        private string to;

        private Entity entity;
        private JoinSequence fromJoinSequence;
        private JoinSequence toJoinSequence;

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
            get { return entityName; }
            set { entityName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Entity Entity
        {
            get { return entity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string From
        {
            get { return @from; }
            set { @from = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public JoinSequence FromJoinSequence
        {
            get { return fromJoinSequence; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string To
        {
            get { return to; }
            set { to = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public JoinSequence ToJoinSequence
        {
            get { return toJoinSequence; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            entity = entityConfigurator.Get(EntityName);
            if (!string.IsNullOrEmpty(from))
            {
                fromJoinSequence = JoinSequence.Parse(entityConfigurator, EntityName, from);
            }
            if (!string.IsNullOrEmpty(to))
            {
                toJoinSequence = JoinSequence.Parse(entityConfigurator, EntityName, to);
            }
        }
    }
}
