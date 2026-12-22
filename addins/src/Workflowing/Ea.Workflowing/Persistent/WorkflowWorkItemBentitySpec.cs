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
using Ea.Workflowing.Runtime;
using Ea.Xml;

namespace Ea.Workflowing.Persistent
{
    /// <summary>
    /// 流程工作项规格说明
    /// </summary>
    [BentityDescription(TokenBfield = nameof(UserNameBfieldName))]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("5fc38903-a022-4fdd-a28c-fb997023044c")] //0389c35f22a0dd4fa28cfb997023044c
    public sealed class WorkflowWorkItemBentitySpec : BentitySpec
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
        public string ActivityInstanceBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [SiciteBfieldDescription(typeof(WorkflowActivityBentitySpec), DeletingMode = CiteDeletingMode.Cascading, IsEmptiable = false)]
        public SiciteBfield ActivityInstanceBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string TypeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [EnumBfieldDescription(typeof(ActivityWorkItemType))]
        public EnumBfield TypeBfield
        {
            get;
            private set;
        }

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
        [XmlIgnore]
        [BiciteBfieldDescription(UserEntityTag.NAME, IsEmptiable = false)]
        public BiciteBfield UserBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string UserNameBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(60)]
        public TextBfield UserNameBfield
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
        /// 顺序数（用于排序）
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
        public string IsActiveBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [BooleanBfieldDescription(UsualMeaning = BooleanMeaning.ActiveInactive, TrueColor = UI.ColorType.Success, FalseColor = UI.ColorType.Secondary)]
        public BooleanBfield IsActiveBfield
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
        public string ResultBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [EnumBfieldDescription(typeof(ActivityWorkItemResult))]
        public EnumBfield ResultBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string NoteBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(500)]
        public TextBfield NoteBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string IsCompletedBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [BooleanBfieldDescription(UsualMeaning = BooleanMeaning.CompletedUncompleted2, TrueColor = UI.ColorType.Success, FalseColor = UI.ColorType.Secondary)]
        public BooleanBfield IsCompletedBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string IsInvalidBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [BooleanBfieldDescription(UsualMeaning = BooleanMeaning.InvalidValid, TrueColor = UI.ColorType.Secondary, FalseColor = UI.ColorType.Success)]
        public BooleanBfield IsInvalidBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string InvalidDetailBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(100)]
        public TextBfield InvalidDetailBfield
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
        /// 触发完成
        /// </summary>
        public string TriggerCompleteBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [Int32BfieldDescription]
        public Int32Bfield TriggerCompleteBfield
        {
            get;
            private set;
        }
    }
}
