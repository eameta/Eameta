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
    /// 流程实例规格说明
    /// </summary>
    [BentityDescription(TokenBfield = nameof(SubjectBfieldName))]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [Guid("3bc38903-24fc-40f3-a729-960d378e812c")] //0389c33bfc24f340a729960d378e812c
    public sealed class WorkflowBentitySpec : BentitySpec
    {
        /// <summary>
        /// 
        /// </summary>
        public string SubjectBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(200)]
        public TextBfield SubjectBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [BiciteBfieldDescription(WorkflowEntityTag.NAME)]
        public BiciteBfield DataBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SponsorBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [BiciteBfieldDescription(UserEntityTag.NAME)]
        public BiciteBfield SponsorBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SponsorNameBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(60)]
        public TextBfield SponsorNameBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string RunningNumberBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [Int64BfieldDescription]
        public Int64Bfield RunningNumberBfield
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
        public string StatusBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [EnumBfieldDescription(typeof(WorkflowInstanceStatus))]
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
        public string ResultBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [EnumBfieldDescription(typeof(WorkflowInstanceResult), InitialValue = "50")]
        public EnumBfield ResultBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string CompletedBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [BooleanBfieldDescription]
        public BooleanBfield CompletedBfield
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
        /// 
        /// </summary>
        public string WorkflowNameBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(100)]
        public TextBfield WorkflowNameBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string WorkflowOriginalIdBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [FieldBfieldDescription]
        public WorkflowBfield WorkflowOriginalIdBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 触发启动
        /// </summary>
        public string TriggerStartBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [Int32BfieldDescription]
        public Int32Bfield TriggerStartBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="runningNumber"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, long runningNumber, out Edata data)
        {
            data = Inquiry.First(runningContext, EntityName, VariableExpression.Eq(RunningNumberBfield.EntityField.Name, runningNumber));
            return data != null;
        }
    }
}
