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
using System.Text;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Field;
using Ea.Data.Spec;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Workflowing.Persistent
{
    /// <summary>
    /// 流程节点前驱规格说明
    /// </summary>
    [BentityDescription]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("ace99c03-a2ad-4308-8c2b-cf3a68e121d7")] //039ce9acada208438c2bcf3a68e121d7
    public sealed class WorkflowActivityPreviousBentitySpec : BentitySpec
    {
        /// <summary>
        /// 
        /// </summary>
        public string WorkflowInstanceBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [SiciteBfieldDescription(typeof(WorkflowBentitySpec), DeletingMode = CiteDeletingMode.Cascading)]
        public SiciteBfield WorkflowInstanceBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string CurrentBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [SiciteBfieldDescription(typeof(WorkflowActivityBentitySpec), DeletingMode = CiteDeletingMode.Cascading)]
        public SiciteBfield CurrentBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PreviousBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [SiciteBfieldDescription(typeof(WorkflowActivityBentitySpec), DeletingMode = CiteDeletingMode.Cascading)]
        public SiciteBfield PreviousBfield
        {
            get;
            private set;
        }
    }
}
