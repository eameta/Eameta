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

using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c4b98303-9f8d-478b-9373-7eb445825dba")] //0383b9c48d9f8b4793737eb445825dba
    public sealed class EntityJoin : SecondaryMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public EntityJoins Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel => Parent;

        /// <summary>
        /// 
        /// </summary>
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSequence JoinSequence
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
            JoinSequence = JoinSequence.Parse(runningContext, Parent.EntityName, JoinPrefix);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return new SecondaryMetaModelPathSegment(nameof(EntityJoins.Items), JoinPrefix);
        }
    }
}
