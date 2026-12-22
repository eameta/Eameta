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
using Ea.Expressive.SystemParameters;
using Ea.Workflowing.Runtime;
using Ea.Xml;

namespace Ea.Workflowing.Persistent
{
    /// <summary>
    /// 流程节点规格说明
    /// </summary>
    [BentityDescription(TokenBfield = nameof(ActivityNameBfieldName))]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("6cc38903-9967-4f77-a667-ce58871431b7")] //0389c36c6799774fa667ce58871431b7
    public sealed class WorkflowActivityBentitySpec : BentitySpec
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
        [SiciteBfieldDescription(typeof(WorkflowBentitySpec), DeletingMode = CiteDeletingMode.Cascading, IsEmptiable = false)]
        public SiciteBfield WorkflowInstanceBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string CreatingAtBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [DateTimeOffsetHighBfieldDescription(InitialValue = "@Sys:CurrentDateTimeOffsetHigh")]
        public DateTimeOffsetHighBfield CreatingAtBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 顺序数（用于并发节点的排序）
        /// </summary>
        public string OrdinalBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 顺序数
        /// </summary>
        [XmlIgnore]
        [Int32BfieldDescription]
        public Int32Bfield OrdinalBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string StartingAtBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [DateTimeOffsetHighBfieldDescription(InitialValue = "@Sys:MinDateTimeOffsetHigh")]
        public DateTimeOffsetHighBfield StartingAtBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string CompletedAtBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [DateTimeOffsetHighBfieldDescription(InitialValue = "@Sys:MaxDateTimeOffsetHigh")]
        public DateTimeOffsetHighBfield CompletedAtBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string TimeconsumingBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [FieldBfieldDescription]
        public TimeSpanBfield TimeconsumingBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string StatusBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [EnumBfieldDescription(typeof(ActivityInstanceStatus))]
        public EnumBfield StatusBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string StatusDetailBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(200)]
        public TextBfield StatusDetailBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ActivityIdBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [FieldBfieldDescription]
        public ActivityBfield ActivityIdBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ActivityNameBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(100)]
        public TextBfield ActivityNameBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ActivityTypeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [EnumBfieldDescription(typeof(ActivityType))]
        public EnumBfield ActivityTypeBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string WorkflowIdBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [FieldBfieldDescription]
        public WorkflowBfield WorkflowIdBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 说明
        /// </summary>
        public string CommentBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 说明
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(100)]
        public TextBfield CommentBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 根节点
        /// </summary>
        public string RootActivityIdBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 根节点（发起加签的最初的节点，加签可以再加签）
        /// </summary>
        [XmlIgnore]
        [FieldBfieldDescription(IsEmptiable = true)]
        public ActivityBfield RootActivityIdBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 加签层级
        /// </summary>
        public string LevelBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 加签层级（0为普通节点）
        /// </summary>
        [XmlIgnore]
        [FieldBfieldDescription]
        public Int32Bfield LevelBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 来源工作项
        /// </summary>
        public string SourceWorkItemBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 来源工作项（发起前加签的工作项）
        /// </summary>
        [XmlIgnore]
        [SiciteBfieldDescription(typeof(WorkflowWorkItemBentitySpec), IsEmptiable = true, DeletingMode = CiteDeletingMode.Cascading)]
        public SiciteBfield SourceWorkItemBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 已发起后加签
        /// </summary>
        public string PostInvokedBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 已发起后加签
        /// </summary>
        [XmlIgnore]
        [BooleanBfieldDescription]
        public BooleanBfield PostInvokedBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 加签审批方式
        /// </summary>
        public string PrePostWorkTypeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 加签审批方式
        /// </summary>
        [XmlIgnore]
        [EnumBfieldDescription(typeof(ManualWorkType))]
        public EnumBfield PrePostWorkTypeBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 加签审批顺序
        /// </summary>
        public string PrePostWorkOrderBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 加签审批顺序
        /// </summary>
        [XmlIgnore]
        [EnumBfieldDescription(typeof(ManualWorkOrder))]
        public EnumBfield PrePostWorkOrderBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 触发激活
        /// </summary>
        public string TriggerActivateBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [Int32BfieldDescription]
        public Int32Bfield TriggerActivateBfield
        {
            get;
            private set;
        }
    }
}
