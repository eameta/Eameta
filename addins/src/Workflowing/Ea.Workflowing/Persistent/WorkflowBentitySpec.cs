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
    [BentityDescription(TokenBfield = nameof(SubjectBfieldName), RunningNumberBfield = nameof(RunningNumberBfieldName), UniqueBfields = new string[] { nameof(DataBfieldName), nameof(WorkflowOriginalIdBfieldName), nameof(PreviousInstanceBfieldName) })]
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
        /// 前一个流程实例（同一表单数据、同一流程族的上一次发起）
        /// </summary>
        public string PreviousInstanceBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 前一个流程实例
        /// </summary>
        [XmlIgnore]
        [FieldBfieldDescription(IsEmptiable = true)]
        public WorkflowInstanceBfield PreviousInstanceBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 是否存在指定数据、指定流程族（OriginalId）的流程实例
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowOriginalId"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public bool ContainsData(IRunningContext runningContext, Comb workflowOriginalId, DataKey dataKey)
        {
            ArgumentNullException.ThrowIfNull(runningContext);
            ArgumentValidation.CheckEmpty(nameof(workflowOriginalId), workflowOriginalId);
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);

            return runningContext.Actuator<IDao>()
                .CreateCriteria(Bentity.EntityName)
                .Add(DataBfield.EntityBicite.BuildEq(dataKey))
                .Add(VariableExpression.Eq(WorkflowOriginalIdBfield.EntityFieldName, workflowOriginalId))
                .Exists();
        }

        /// <summary>
        /// 获取指定数据、指定流程族（OriginalId）下的最新流程实例（链尾）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowOriginalId"></param>
        /// <param name="dataKey"></param>
        /// <param name="instanceId">最新实例标识，不存在时为空</param>
        /// <returns>是否存在流程实例</returns>
        public bool TryGetLatestInstance(IRunningContext runningContext, Comb workflowOriginalId, DataKey dataKey, out Comb instanceId)
        {
            ArgumentNullException.ThrowIfNull(runningContext);
            ArgumentValidation.CheckEmpty(nameof(workflowOriginalId), workflowOriginalId);
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);

            Edata data = runningContext.Actuator<IDao>()
                .CreateCriteria(Bentity.EntityName)
                .Add(DataBfield.EntityBicite.BuildEq(dataKey))
                .Add(VariableExpression.Eq(WorkflowOriginalIdBfield.EntityFieldName, workflowOriginalId))
                .AddOrder(Order.Desc(RunningNumberBfield.EntityFieldName))
                .AddOrder(Order.Desc(Bentity.Entity.IdFieldName))
                .SetMaxResults(1)
                .UniqueResult();

            if (data == null)
            {
                instanceId = Comb.Empty;
                return false;
            }

            instanceId = data.Id;
            return true;
        }

        /// <summary>
        /// 获取指定表单数据的全部流程实例（按流水号、主键倒序，最近的在前）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public IList<Edata> GetInstances(IRunningContext runningContext, DataKey dataKey)
        {
            ArgumentNullException.ThrowIfNull(runningContext);
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);

            return runningContext.Actuator<IDao>()
                .CreateCriteria(Bentity.EntityName)
                .Add(DataBfield.EntityBicite.BuildEq(dataKey))
                .AddOrder(Order.Desc(RunningNumberBfield.EntityFieldName))
                .AddOrder(Order.Desc(Bentity.Entity.IdFieldName))
                .List();
        }

        /// <summary>
        /// 判断指定流程是否可以对该表单数据发起（含数据先决条件与重复发起限制）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflow"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool CanStart(IRunningContext runningContext, Workflow workflow, Edata data)
        {
            ArgumentNullException.ThrowIfNull(runningContext);
            ArgumentNullException.ThrowIfNull(workflow);
            ArgumentNullException.ThrowIfNull(data);

            if (!workflow.IsSatisfied(runningContext, data))
            {
                return false;
            }

            if (!workflow.AllowRepeatStart
                && !data.DataKey.IsEmpty
                && ContainsData(runningContext, workflow.OriginalId, data.DataKey))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 是否存在指定数据的流程（避免重复发起）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public bool ContainsData(IRunningContext runningContext, DataKey dataKey)
        {
            ArgumentNullException.ThrowIfNull(runningContext);
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);

            return runningContext.Actuator<IDao>()
                .CreateCriteria(Bentity.EntityName)
                .Add(DataBfield.EntityBicite.BuildEq(dataKey))
                .Exists();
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
