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
using Ea.Acting;
using Ea.Data;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;
using Ea.Text;
using Ea.Workflowing.Persistent;
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Security;
using Ea.Authentication;
using Ea.Workflowing.Graphic;
using System.Linq;
using Ea.Workflowing.Runtime;

namespace Ea.Workflowing
{
    /// <summary>
    /// 流程（类似钉钉流程）
    /// </summary>
    /// <remarks>
    /// 流程要点：
    /// <list type="number">无环</list>
    /// <list type="number">同一个分支节点的多条分支，必须汇聚到同一个汇聚节点</list>
    /// <list type="number">节点只能为普通、分支、汇聚三种类型中的一个，不能兼有</list>
    /// </remarks>
    [XmlSerializable]
    [GuidAttribute("193e7c03-d413-4efb-8faa-b79baf710452")] //037c3e1913d4fb4e8faab79baf710452
    public sealed class Workflow: PrimaryMetaModelWithDisplayNameCombIdentified, IJoinBentityParent
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH = "Workflow";

        /// <summary>
        /// 用于异或计算生成编辑布局
        /// </summary>
        static readonly Comb TEMPLATE_EDIT_PRESENCE = Comb.NewComb("e7e00418b5009f4d81d1b5045143638a");

        private Comb originalId;
        private bool obsolete;
        private ActivityCollection activities;
        private WorkflowTransitionCollection transitions;
        private ActionSet startActionSet;
        private ActionSet endActionSet;
        private ActionSet deletingActionSet;
        private ActionSet agreeActionSet;
        private ActionSet refuseActionSet;
        private OptionalActionSetCollection optionalActionSets;
        private TextBuilding subjectBuilding;

        private ExpressionResource expressionResource4Data;
        private JoinBentityRoot readableBfields;
        private JoinBentityRoot writableBfields;
        private BentityRuntimeAccess bentityRuntimeAccess;

        private Comb? executingPresenceId;

        /// <summary>
        /// 起源标识（相同起源的流程只能有一个为发布状态）
        /// </summary>
        public Comb OriginalId
        {
            get => originalId.IsEmpty ? Id : originalId;
            set => originalId = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Version
        {
            get;
            set;
        } = 1;

        /// <summary>
        /// 
        /// </summary>
        public Comb ModuleId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Module Module
        {
            get;
            private set;
        }

        #region 流程表单

        /// <summary>
        /// 表单名
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 表单
        /// </summary>
        [XmlIgnore]
        public Bentity Bentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 数据先决条件
        /// </summary>
        public Expression DataPrecondition
        {
            get;
            set;
        }

        /// <summary>
        /// 是否自动绑定表单上的数据记录状态字段（枚举类型为 DataRecordStatus 且唯一的字段）
        /// </summary>
        public bool AutoBindDataRecordStatusBfield
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 指定的数据记录状态字段（自动绑定关闭时有效）
        /// </summary>
        public string SpecifiedDataRecordStatusBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 表单上的数据记录状态字段
        /// </summary>
        [XmlIgnore]
        public EnumBfield DataRecordStatusBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取表单上的数据记录状态字段（枚举类型为 DataRecordStatus），没有时返回空
        /// </summary>
        /// <returns></returns>
        public EnumBfield GetDataRecordStatusBfield()
        {
            if (Bentity == null)
            {
                return null;
            }

            if (AutoBindDataRecordStatusBfield)
            {
                List<EnumBfield> fields = Bentity.GetFields<EnumBfield>()
                    .Where(field => field.EnumType == typeof(DataRecordStatus))
                    .ToList();
                return fields.Count == 1 ? fields[0] : null;
            }

            if (string.IsNullOrEmpty(SpecifiedDataRecordStatusBfieldName))
            {
                return null;
            }

            EnumBfield specified = Bentity.GetFields<EnumBfield>()
                .FirstOrDefault(field => field.Name == SpecifiedDataRecordStatusBfieldName);
            return specified != null && specified.EnumType == typeof(DataRecordStatus) ? specified : null;
        }
        
        /// <summary>
        /// 启用执行用布局
        /// </summary>
        public bool EnableExecutingPresence
        {
            get;
            set;
        }

        /// <summary>
        /// 是否允许对同一表单数据重复发起流程（默认不允许，即同一流程族下存在流程实例后不能再发起）
        /// </summary>
        public bool AllowRepeatStart
        {
            get;
            set;
        }

        #region 可读字段

        /// <summary>
        /// 可读字段
        /// </summary>
        public JoinBentityRoot Readables
        {
            get { return readableBfields ??= new JoinBentityRoot() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                readableBfields = value;
            }
        }

        /// <summary>
        /// 可读实体字段
        /// </summary>
        public JoinFieldBits ReadableFields
        {
            get;
            private set;
        }

        #endregion

        #region 可写字段

        /// <summary>
        /// 可写字段
        /// </summary>
        public JoinBentityRoot Writables
        {
            get { return writableBfields ??= new JoinBentityRoot() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                writableBfields = value;
            }
        }

        /// <summary>
        /// 可写实体字段
        /// </summary>
        public JoinFieldBits WritableFields
        {
            get;
            private set;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public BentityRuntimeAccess BentityRuntimeAccess
        {
            get => bentityRuntimeAccess;
        }

        #endregion

        /// <summary>
        /// 发布状态
        /// </summary>
        [XmlIgnore]
        public WorkflowPublishingStatus PublishingStatus
        {
            get;
            internal set;
        }

        /// <summary>
        /// 是否发布，发布会导致旧版本被废弃
        /// </summary>
        public bool Released
        {
            get;
            set;
        }

        /// <summary>
        /// 是否废弃，即流程定义不再使用，且也不会发布新版本
        /// </summary>
        public bool Obsolete
        {
            get => obsolete && Released;
            set => obsolete = value;
        }

        /// <summary>
        /// 活动集合
        /// </summary>
        public ActivityCollection Activities
        {
            get { return activities ??= new ActivityCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        public TextBuilding SubjectBuilding
        {
            get => subjectBuilding ?? SetSubjectBuilding(new TextBuilding());
            set => SetSubjectBuilding(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private TextBuilding SetSubjectBuilding(TextBuilding value)
        {
            subjectBuilding = value;
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(SubjectBuilding);
            }
            return subjectBuilding;
        }

        /// <summary>
        /// 开始活动
        /// </summary>
        [XmlIgnore]
        public StartActivity StartActivity
        {
            get { return Activities.Start; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public WorkflowTransitionCollection Transitions
        {
            get { return transitions ??= new WorkflowTransitionCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        internal void ClearTransitionCache()
        {
            transitions = null;
        }

        #region 启动时动作集

        /// <summary>
        /// 启动时动作集
        /// </summary>
        public ActionSet StartActionSet
        {
            get => startActionSet ?? SetStartActionSet(new ActionSet());
            set => SetStartActionSet(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetStartActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(StartActionSet);
            }
            startActionSet = value;
            return startActionSet;
        }

        #endregion

        #region 结束时动作集

        /// <summary>
        /// 结束时动作集
        /// </summary>
        public ActionSet EndActionSet
        {
            get => endActionSet ?? SetEndActionSet(new ActionSet());
            set => SetEndActionSet(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetEndActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(EndActionSet);
            }
            endActionSet = value;
            return endActionSet;
        }

        #endregion

        #region 删除时动作集

        /// <summary>
        /// 删除时动作集
        /// </summary>
        public ActionSet DeletingActionSet
        {
            get => deletingActionSet ?? SetDeletingActionSet(new ActionSet());
            set => SetDeletingActionSet(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetDeletingActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(DeletingActionSet);
            }
            deletingActionSet = value;
            return deletingActionSet;
        }

        #endregion

        #region 同意时动作集

        /// <summary>
        /// 同意时动作集
        /// </summary>
        public ActionSet AgreeActionSet
        {
            get => agreeActionSet ?? SetAgreeActionSet(new ActionSet());
            set => SetAgreeActionSet(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetAgreeActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(AgreeActionSet);
            }
            agreeActionSet = value;
            return agreeActionSet;
        }

        #endregion

        #region 拒绝时动作集

        /// <summary>
        /// 拒绝时动作集
        /// </summary>
        public ActionSet RefuseActionSet
        {
            get => refuseActionSet ?? SetRefuseActionSet(new ActionSet());
            set => SetRefuseActionSet(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetRefuseActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(RefuseActionSet);
            }
            refuseActionSet = value;
            return refuseActionSet;
        }

        #endregion

        /// <summary>
        /// 可选动作集
        /// </summary>
        public OptionalActionSetCollection OptionalActionSets
        {
            get => optionalActionSets ??= new OptionalActionSetCollection(this, nameof(OptionalActionSets));
        }

        /// <summary>
        /// 是否为空
        /// </summary>
        /// <returns></returns>
        public bool IsEmpty()
        {
            return Activities.Count <= 1;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public WorkflowVersionHistory VersionHistory
        {
            get;
            internal set;
        }

        /// <summary>
        /// 判断是否可切换发布状态至目标状态
        /// </summary>
        /// <param name="targetStatus"></param>
        /// <returns></returns>
        public bool CanChangeTo(WorkflowPublishingStatus targetStatus)
        {
            switch (PublishingStatus)
            {
                case WorkflowPublishingStatus.Obsolete:
                    // 已废弃的流程定义可以切换为已发布
                    return targetStatus == WorkflowPublishingStatus.Released && this == VersionHistory.Obsolete;

                case WorkflowPublishingStatus.Released:
                    // 已发布的流程定义可以切换为修订中或已废弃
                    // 但不能有正在修订的流程
                    return (targetStatus == WorkflowPublishingStatus.Revising || targetStatus == WorkflowPublishingStatus.Obsolete) && VersionHistory.Revising == null;

                case WorkflowPublishingStatus.Revising:
                    // 修订中的流程可以切换为已发布
                    return targetStatus == WorkflowPublishingStatus.Released && this == VersionHistory.Revising;

                default:
                    throw new NotSupportedException(PublishingStatus.ToString());
            }
        }

        /// <summary>
        /// 仅用于发起流程时针对表单数据的先决条件
        /// </summary>
        public ExpressionResource ExpressionResource4Data
        {
            get => expressionResource4Data;
        }

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);
            InstanceData = DataItemResource.Create<Edata>(false, OriginalId, nameof(InstanceData), nameof(InstanceData))
                .AddSpecs(bentitySpec.Bentity.ToSpecs())
                .AddDisplayName((rc) => rc.Kernel.Resource.GetPropertyString(GetType(), nameof(InstanceData)));

            if (!string.IsNullOrEmpty(EntityName))
            {
                Bentity = runningContext.Service<IBentityService>().Get(EntityName);
                Data = DataItemResource.Create<Edata>(false, OriginalId, nameof(Data), string.Empty)
                        .AddSpecs(Bentity.ToSpecs())
                        .AddDisplayName((rc) => rc.Kernel.Resource.GetPropertyString(GetType(), nameof(Data)));

                // 数据记录状态字段（枚举类型为 DataRecordStatus）
                DataRecordStatusBfield = GetDataRecordStatusBfield();

                Readables.Initialize(runningContext);
                Writables.Initialize(runningContext);
                bentityRuntimeAccess = new BentityRuntimeAccess(Readables, Writables);
            }

            expressionResource4Data = ExpressionResource.Create(runningContext, true);
            expressionResource4Data.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext,
                Bentity == null ? null : new string[] { nameof(Data) }, null));

            StartingAt = DataItemResource.Create<DateTimeOffset>(false, OriginalId, nameof(StartingAt))
                .AddDisplayName((rc) => rc.Kernel.Resource.GetPropertyString(GetType(), nameof(StartingAt)));
            CompletedAt = DataItemResource.Create<DateTimeOffset>(false, OriginalId, nameof(CompletedAt))
                .AddDisplayName((rc) => rc.Kernel.Resource.GetPropertyString(GetType(), nameof(CompletedAt)));
            Sponsor = DataItemResource.Create<DataKey>(false, OriginalId, nameof(Sponsor))
                .AddDisplayName((rc) => rc.Kernel.Resource.GetPropertyString(GetType(), nameof(Sponsor)));
            Subject = DataItemResource.Create<string>(false, OriginalId, nameof(Subject))
                .AddDisplayName((rc) => rc.Kernel.Resource.GetPropertyString(GetType(), nameof(Subject)));

            ExpressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext,
                Bentity == null ? new string[] { nameof(InstanceData) } : new string[] { nameof(Data), nameof(InstanceData) },
                new string[] { nameof(StartingAt), nameof(CompletedAt), nameof(Sponsor), nameof(Subject) }));

            try
            {
                if (ModuleId.IsEmpty)
                {
                    Module = Bentity?.Module ?? Module.Unknow;
                }
                else
                {
                    Module = runningContext.Service<IModuleService>().Get(ModuleId);
                }
            }
            catch
            {
                Module = Bentity?.Module ?? Module.Unknow;
            }

            SubjectBuilding?.Initialize(runningContext);

            Activities.InternalInitialize(runningContext);

            StartActionSet.Initialize(runningContext);
            EndActionSet.Initialize(runningContext);
            DeletingActionSet.Initialize(runningContext);
            OptionalActionSets.Initialize(runningContext);
        }

        #endregion

        #region 元模型相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH, Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            if (targetModel is not Activity targetActivity || targetActivity.Parent.Id != Id)
            {
                return (MetaModelDependentLevel.None, this);
            }

            if (targetActivity.HasAfferent() || targetActivity == targetActivity.Parent.StartActivity)
            {
                // 依赖由本流程的下级活动持有
                return (MetaModelDependentLevel.Strong, targetActivity);
            }
            return (MetaModelDependentLevel.None, this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnSetting(IRunningContext runningContext)
        {
            base.OnSetting(runningContext);

            // 检查是否可以正确输出流程图
            // 注意这里不调用ToJson，避免在模型变更时期使用表达式资源，导致一些错误
            Line graph = new Line();
            ProcessActivity(runningContext, graph, StartActivity);
        }

        #endregion

        #region 表达式资源项

        /// <summary>
        /// 流程实例数据
        /// </summary>
        [XmlIgnore]
        public DataItemResource InstanceData
        {
            get;
            private set;
        }

        /// <summary>
        /// 流程实例表单数据
        /// </summary>
        [XmlIgnore]
        public DataItemResource Data
        {
            get;
            private set;
        }

        /// <summary>
        /// 流程实例开始时间
        /// </summary>
        [XmlIgnore]
        public DataItemResource StartingAt
        {
            get;
            private set;
        }

        /// <summary>
        /// 流程实例结束时间
        /// </summary>
        [XmlIgnore]
        public DataItemResource CompletedAt
        {
            get;
            private set;
        }

        /// <summary>
        /// 流程实例发起人
        /// </summary>
        [XmlIgnore]
        public DataItemResource Sponsor
        {
            get;
            private set;
        }

        /// <summary>
        /// 流程实例标题
        /// </summary>
        [XmlIgnore]
        public DataItemResource Subject
        {
            get;
            private set;
        }

        #endregion

        #region 数据是否可以发起流程

        /// <summary>
        /// 数据是否可以发起流程
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool IsSatisfied(IRunningContext runningContext, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);

            if (Bentity == null)
            {
                return true;
            }

            if (Bentity.EntityName != data.EntityName)
            {
                return false;
            }

            if (Expression.IsNullOrEmpty(DataPrecondition))
            {
                return true;
            }

            ExpressionContext expressionContext = new ExpressionContext(null, ExpressionResource);
            expressionContext.VariableSources.Set(Data.GlobalName, data);
            return DataPrecondition.Evaluate<bool>(runningContext, expressionContext);
        }

        #endregion

        #region 图形

        /// <summary>
        /// 获取流程图
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public (JsonArray Graph, string Hash) GetGraph(IRunningContext runningContext)
        {
            // 为了避免死循环（有递归调用，先检查是否存在循环依赖）


            Line graph = new Line();
            ProcessActivity(runningContext, graph, StartActivity);
            JsonArray json = graph.ToJson(runningContext);
            string hash = HashUtil.Compute(HashType.Md5, BinaryFormatType.Base64UrlSafe, json.ToJsonString());
            return (json, hash);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="line"></param>
        /// <param name="currentActivity"></param>
        /// <returns>遇到汇聚节点中断递归，并返回该汇聚节点</returns>
        private static Activity ProcessActivity(IRunningContext runningContext, Line line, Activity currentActivity)
        {
            int transitionCount = currentActivity.Transitions.Count;
            if (transitionCount == 0)
            {
                // 无连接弧
                // 无下一节点
                line.Add(new Node() { Activity = currentActivity });
            }
            else if (transitionCount == 1)
            {
                // 一条连接弧
                line.Add(new Node() { Activity = currentActivity });
                Activity next = currentActivity.Transitions.First().ToActivity;
                // 下一节点是汇聚节点
                if (next.IsJoin())
                {
                    return next;
                }
                else
                {
                    // 继续下一节点
                    return ProcessActivity(runningContext, line, next);
                }
            }
            else
            {
                // 多条连接弧
                // 分支节点
                BranchNode branchNode = new BranchNode() { Activity = currentActivity };
                line.Add(branchNode);
                // 简单流程：一起分支，一起汇聚
                // 即N个分支，必然有N个汇聚，如果某分支再子分支，也必须在汇聚前汇聚子分支
                Activity join = null;
                foreach (Transition transition in currentActivity.Transitions)
                {
                    Line branchLine = new Line() { Transition = transition };
                    branchNode.Lines.Add(branchLine);

                    Activity result;
                    if (transition.ToActivity.IsJoin())
                    {
                        result = transition.ToActivity;
                    }
                    else
                    {
                        result = ProcessActivity(runningContext, branchLine, transition.ToActivity);
                    }

                    if (result != null)
                    {
                        if (join == null)
                        {
                            join = result;
                        }
                        else
                        {
                            // 汇聚节点不同，不是简单流程
                            if (join != result)
                            {
                                throw new WorkflowException("本流程不是简单流程，无法使用简单图形解析");
                            }
                        }
                    }
                }

                if (join != null)
                {
                    return ProcessActivity(runningContext, line, join);
                }
            }

            return null;
        }

        #endregion

        #region 布局

        /// <summary>
        /// 通用（查看）布局Id
        /// </summary>
        public Comb PresenceId
        {
            get => OriginalId;
        }

        /// <summary>
        /// 执行用布局Id
        /// </summary>
        public Comb ExecutingPresenceId
        {
            get
            {
                if (EnableExecutingPresence)
                {
                    return executingPresenceId ??= PresenceId.Xor(TEMPLATE_EDIT_PRESENCE);
                }
                else
                {
                    return PresenceId;
                }
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static Workflow CreateSample(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            Bentity bentity = BentitySpec.Get<LoginableBentitySpec>(runningContext).Bentity;
            Workflow workflow = new Workflow()
            {
                EntityName = bentity.EntityName
            };
            workflow.Bentity = bentity;

            return workflow;
        }
    }
}
