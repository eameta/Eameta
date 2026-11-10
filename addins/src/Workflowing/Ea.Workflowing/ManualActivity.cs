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

using Antlr.Runtime;
using Ea.Acting;
using Ea.Authorization;
using Ea.Collections;
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Text;
using Ea.Workflowing.Properties;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Ea.Workflowing
{
    /// <summary>
    /// 人工活动，即需要人参与的活动
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("124d7c03-dc1f-4146-8621-8f0530d9688c")] //037c4d121fdc464186218f0530d9688c
    public sealed class ManualActivity: AbstractManualActivity, IJoinBentityParent
    {
        private ManualActivityParticipantCollection executors;
        private ManualActivityParticipantCollection ccs;
        private ManualActivityParticipantCollection alternates;

        private TextBuilding completedValidatingMessage;
        private ActionSet activatedActionSet;
        private ActionSet completedActionSet;
        private ActionSet executorCompletedActionSet;

        JoinBentityRoot readableBfields;
        JoinBentityRoot writableBfields;

        private bool refuseFirst = true;
        private ManualWorkOrder workOrder = ManualWorkOrder.Concurrent;

        /// <summary>
        /// 
        /// </summary>
        public override ActivityType Type => ActivityType.Manual;

        /// <summary>
        /// 人工节点类型
        /// </summary>
        [XmlIgnoreValue(ManualType.AgreeOrRefuse)]
        public ManualType ManualType
        {
            get;
            set;
        } = ManualType.AgreeOrRefuse;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override ManualType GetManualType(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return ManualType;
        }

        /// <summary>
        /// 绑定上次人员（用于节点被多次执行的情况）
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool BindPreviousParticipants
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 协作模式
        /// </summary>
        [XmlIgnoreValue(ManualWorkType.Or)]
        public ManualWorkType WorkType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override ManualWorkType GetWorkType(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return WorkType;
        }

        /// <summary>
        /// 一票否决（或签时恒为真）
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool RefuseFirst
        {
            get => refuseFirst || WorkType == ManualWorkType.Or;
            set => refuseFirst = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override bool GetRefuseFirst(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return RefuseFirst;
        }

        /// <summary>
        /// 协作顺序
        /// </summary>
        [XmlIgnoreValue(ManualWorkOrder.Concurrent)]
        public ManualWorkOrder WorkOrder
        {
            get => WorkType == ManualWorkType.Or ? ManualWorkOrder.Concurrent : workOrder;
            set => workOrder = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override ManualWorkOrder GetWorkOrder(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return WorkOrder;
        }

        /// <summary>
        /// 结束比率（用于会签方式）
        /// </summary>
        [XmlIgnoreValue(0)]
        public decimal EndBoundRatio
        {
            get;
            set;
        } = 0m;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override decimal GetEndBoundRatio(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return EndBoundRatio;
        }

        /// <summary>
        /// 结束数（用于会签方式）
        /// </summary>
        [XmlIgnoreValue(0)]
        public int EndBound
        {
            get;
            set;
        } = 0;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override int GetEndBound(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return EndBound;
        }

        /// <summary>
        /// 主办人为空时措施
        /// </summary>
        public ManualNobodyMeasure NobodyMeasure
        {
            get;
            set;
        }

        /// <summary>
        /// 要求备注文字数
        /// </summary>
        [XmlIgnoreValue(0)]
        public int RequireNoteLength
        {
            get;
            set;
        }

        /// <summary>
        /// 并发流出
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool ConcurrentTransiting
        {
            get;
            set;
        }

        /// <summary>
        /// 是否是并发流出
        /// </summary>
        /// <returns></returns>
        public override bool IsConcurrentTransiting()
        {
            return ConcurrentTransiting;
        }

        #region 加签类属性

        /// <summary>
        /// 前加签层数上限，-1表示自动取环境值，0表示不允许前加签，最大值表示不限
        /// </summary>
        [XmlIgnoreValue(-1)]
        public int PreLevelLimit
        {
            get;
            set;
        } = -1;

        /// <summary>
        /// 获取前加签层数上限值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public int GetPreLevelLimit(IRunningContext runningContext)
        {
            if (PreLevelLimit >= 0)
            {
                return PreLevelLimit;
            }
            else
            {
                // 取环境值
                return int.MaxValue;
            }
        }

        /// <summary>
        /// 前加签说明字数要求，-1表示自动取环境值，0表示不限制
        /// </summary>
        [XmlIgnoreValue(-1)]
        public int PreCommentRequire
        {
            get;
            set;
        } = -1;

        /// <summary>
        /// 获取前加签说明字数要求，-1表示自动取环境值，0表示不限制
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public int GetPreCommentRequire(IRunningContext runningContext)
        {
            if (PreCommentRequire >= 0)
            {
                return PreCommentRequire;
            }
            else
            {
                // 取环境值
                return int.MaxValue;
            }
        }

        /// <summary>
        /// 后加签层数上限，-1表示自动取环境值，0表示不允许前加签，最大值表示不限
        /// </summary>
        [XmlIgnoreValue(-1)]
        public int PostLevelLimit
        {
            get;
            set;
        } = -1;

        /// <summary>
        /// 获取后加签层数上限值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public int GetPostLevelLimit(IRunningContext runningContext)
        {
            if (PostLevelLimit >= 0)
            {
                return PostLevelLimit;
            }
            else
            {
                // 取环境值
                return int.MaxValue;
            }
        }

        /// <summary>
        /// 前加签说明字数要求，-1表示自动取环境值，0表示不限制
        /// </summary>
        [XmlIgnoreValue(-1)]
        public int PostCommentRequire
        {
            get;
            set;
        } = -1;

        /// <summary>
        /// 获取前加签说明字数要求，-1表示自动取环境值，0表示不限制
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public int GetPostCommentRequire(IRunningContext runningContext)
        {
            if (PostCommentRequire >= 0)
            {
                return PostCommentRequire;
            }
            else
            {
                // 取环境值
                return int.MaxValue;
            }
        }

        /// <summary>
        /// 获取前后加签层数可用值
        /// </summary>
        /// <returns></returns>
        public static int[] GetPrePostLevelValues()
        {
            return new int[] { -1, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, int.MaxValue };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetPrePostLevelText(Kernel kernel, int value)
        {
            switch (value)
            {
                case -1:
                    return kernel.Resource.GetString(UsualText.AutoBrackets);

                case 0:
                    return $"0 {kernel.Resource.GetString(UsualText.Disable)}";

                case int.MaxValue:
                    return kernel.Resource.GetString(UsualText.Unlimited);

                default:
                    if (value > 0 && value <= 9)
                    {
                        return value.ToString();
                    }
                    else
                    {
                        throw new ArgumentOutOfRangeException(nameof(value), "值超出范围");
                    }
            }
        }

        /// <summary>
        /// 获取前后说明字数要求可用值
        /// </summary>
        /// <returns></returns>
        public static int[] GetPrePostCommentValues()
        {
            return new int[] { -1, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetPrePostCommentText(Kernel kernel, int value)
        {
            switch (value)
            {
                case -1:
                    return kernel.Resource.GetString(UsualText.AutoBrackets);

                case 0:
                    return $"0 {kernel.Resource.GetString(UsualText.Unlimited)}";

                default:
                    if (value > 0)
                    {
                        return value.ToString();
                    }
                    else
                    {
                        throw new ArgumentOutOfRangeException(nameof(value), "值超出范围");
                    }
            }
        }

        #endregion

        #region 布局及字段读写控制

        /// <summary>
        /// 是否采用特殊布局
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsSpeicalPresence
        {
            get;
            set;
        }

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
        /// 
        /// </summary>
        Bentity IJoinBentityParent.Bentity => Parent?.Bentity;

        #endregion

        #region 动作集

        /// <summary>
        /// 同意动作集
        /// </summary>
        public Comb AgreeActionSetId
        {
            get;
            set;
        }

        /// <summary>
        /// 同意动作集
        /// </summary>
        public OptionalActionSet AgreeActionSet
        {
            get;
            private set;
        }

        /// <summary>
        /// 拒绝动作集
        /// </summary>
        public Comb RefuseActionSetId
        {
            get;
            set;
        }

        /// <summary>
        /// 拒绝动作集
        /// </summary>
        public OptionalActionSet RefuseActionSet
        {
            get;
            private set;
        }

        /// <summary>
        /// 执行结果动作集
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="executor"></param>
        /// <param name="isInstantiating">是否示例化</param>
        internal void ExecuteResultActionSet(IRunningContext runningContext, ActivityExecutor executor, bool isInstantiating)
        {
            if (AgreeActionSet == null && RefuseActionSet == null)
            {
                return;
            }

            OptionalActionSet optionalActionSet = null;
            if (executor.Result == ActivityWorkItemResult.Agree)
            {
                // 执行同意动作
                optionalActionSet = AgreeActionSet;
            }
            else if (executor.Result == ActivityWorkItemResult.Refuse)
            {
                // 执行拒绝动作
                optionalActionSet = RefuseActionSet;
            }

            if (optionalActionSet != null)
            {
                optionalActionSet.ActionSet.Execute(runningContext, executor.ActivityInstance.CreateExpressionContext(runningContext));
            }
        }

        #endregion

        /// <summary>
        /// 审批人（选择选项并填写意见）
        /// </summary>
        public ManualActivityParticipantCollection Executors
        {
            get => executors ??= new ManualActivityParticipantCollection(this, nameof(Executors));
        }

        /// <summary>
        /// 候补人（审批人为空时用于替补审批人）
        /// </summary>
        public ManualActivityParticipantCollection Alternates
        {
            get => alternates ??= new ManualActivityParticipantCollection(this, nameof(Alternates));
        }

        /// <summary>
        /// 审批前抄送
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool CcBeforeExecuting
        {
            get;
            set;
        }

        /// <summary>
        /// 抄送人（只能查看）
        /// </summary>
        public ManualActivityParticipantCollection Ccs
        {
            get => ccs ??= new ManualActivityParticipantCollection(this, nameof(Ccs));
        }

        /// <summary>
        /// 完成时验证条件
        /// </summary>
        public Expression CompletedValidatingCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 完成时验证条件提示语
        /// </summary>
        public TextBuilding CompletedValidatingMessage
        {
            get => completedValidatingMessage ?? SetCompletedValidatingMessage(new TextBuilding());
            set => SetCompletedValidatingMessage(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private TextBuilding SetCompletedValidatingMessage(TextBuilding value)
        {
            completedValidatingMessage = value;
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(CompletedValidatingMessage);
            }
            return completedValidatingMessage;
        }

        #region 运行时指定

        /// <summary>
        /// 启用分派人指定主办人及抄送人（即动态指定）
        /// </summary>
        public bool EnableAssign
        {
            get;
            set;
        }

        #endregion

        #region 节点激活后动作集

        /// <summary>
        /// 节点激活后动作集
        /// </summary>
        public ActionSet ActivatedActionSet
        {
            get => activatedActionSet ?? SetActivatedActionSet(new ActionSet());
            set => SetActivatedActionSet(value);
        }

        /// <summary>
        /// 节点激活后动作集
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetActivatedActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(ActivatedActionSet);
            }
            activatedActionSet = value;
            return activatedActionSet;
        }

        #endregion

        #region 节点完成后动作集

        /// <summary>
        /// 节点完成后动作集
        /// </summary>
        public ActionSet CompletedActionSet
        {
            get => completedActionSet ?? SetCompletedActionSet(new ActionSet());
            set => SetCompletedActionSet(value);
        }

        /// <summary>
        /// 节点完成后动作集
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetCompletedActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(CompletedActionSet);
            }
            completedActionSet = value;
            return completedActionSet;
        }

        #endregion

        #region 主办完成后动作集

        /// <summary>
        /// 主办完成后动作集
        /// </summary>
        public ActionSet ExecutorCompletedActionSet
        {
            get => executorCompletedActionSet ?? SetExecutorCompletedActionSet(new ActionSet());
            set => SetExecutorCompletedActionSet(value);
        }

        /// <summary>
        /// 主办完成后动作集
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetExecutorCompletedActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(ExecutorCompletedActionSet);
            }
            executorCompletedActionSet = value;
            return executorCompletedActionSet;
        }

        #endregion

        #region 节点完成后调用

        /// <summary>
        ///  节点完成后调用
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="activityInstance"></param>
        internal void AfterActivityEnd(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance activityInstance)
        {
            // 执行节点完成后动作集
        }

        #endregion

        #region 表达式相关

        /// <summary>
        /// 主办人数
        /// </summary>
        public DataItemResource ExecutorCount
        {
            get;
            private set;
        }

        /// <summary>
        /// 抄送人数
        /// </summary>
        public DataItemResource CcCount
        {
            get;
            private set;
        }

        /// <summary>
        /// 同意人数
        /// </summary>
        public DataItemResource AgreeCount
        {
            get;
            private set;
        }

        /// <summary>
        /// 拒绝人数
        /// </summary>
        public DataItemResource RefuseCount
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parameters"></param>
        protected override void PrepareParameters(IRunningContext runningContext, ICollection<string> parameters)
        {
            base.PrepareParameters(runningContext, parameters);

            // 主办人数
            ExecutorCount = DataItemResource.Create<int>(false, Id, nameof(ExecutorCount))
                .AddDisplayName((rc) => string.Format(Resources.PropertyRes_Ea_Workflowing_ManualActivity_ExecutorCount, DisplayName.Get(rc)));
            parameters.Add(nameof(ExecutorCount));

            // 抄送人数
            CcCount = DataItemResource.Create<int>(false, Id, nameof(CcCount))
                .AddDisplayName((rc) => string.Format(Resources.PropertyRes_Ea_Workflowing_ManualActivity_CcCount, DisplayName.Get(rc)));
            parameters.Add(nameof(CcCount));

            // 同意数
            AgreeCount = DataItemResource.Create<int>(false, Id, nameof(AgreeCount))
                .AddDisplayName((rc) => string.Format(Resources.PropertyRes_Ea_Workflowing_ManualActivity_AgreeCount, DisplayName.Get(rc)));
            parameters.Add(nameof(AgreeCount));

            // 拒绝数
            RefuseCount = DataItemResource.Create<int>(false, Id, nameof(RefuseCount))
                .AddDisplayName((rc) => string.Format(Resources.PropertyRes_Ea_Workflowing_ManualActivity_RefuseCount, DisplayName.Get(rc)));
            parameters.Add(nameof(RefuseCount));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="activityInstance"></param>
        /// <param name="expressionContext"></param>
        internal override void ProcessExpressionContext(IRunningContext runningContext, ActivityInstance activityInstance, ExpressionContext expressionContext)
        {
            base.ProcessExpressionContext(runningContext, activityInstance, expressionContext);
            expressionContext.Parameters.Set(ExecutorCount.GlobalName, activityInstance.Executors.Count);
            expressionContext.Parameters.Set(CcCount.GlobalName, activityInstance.Ccs.Count);
            expressionContext.Parameters.Set(AgreeCount.GlobalName, activityInstance.Executors.Count(executor => executor.Result == ActivityWorkItemResult.Agree));
            expressionContext.Parameters.Set(RefuseCount.GlobalName, activityInstance.Executors.Count(executor => executor.Result == ActivityWorkItemResult.Refuse));
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            // 表达式资源

            Executors.Initialize(runningContext);
            Ccs.Initialize(runningContext);
            Alternates.Initialize(runningContext);

            ActivatedActionSet.Initialize(runningContext);
            CompletedActionSet.Initialize(runningContext);
            ExecutorCompletedActionSet.Initialize(runningContext);

            if (!AgreeActionSetId.IsEmpty)
            {
                AgreeActionSet = Parent.OptionalActionSets.Get(AgreeActionSetId);
            }
            if (!RefuseActionSetId.IsEmpty)
            {
                RefuseActionSet = Parent.OptionalActionSets.Get(RefuseActionSetId);
            }

            StringBuilder errorBuilder = new StringBuilder();
            if (ManualType == ManualType.Cc)
            {
                if (Ccs.Count == 0)
                {
                    errorBuilder.Append("未选择抄送人");
                }
            }
            else
            {
                if (Executors.Count == 0)
                {
                    errorBuilder.Append("未选择主办人");
                }
            }
            Error = errorBuilder.ToString();
        }

        #endregion

        /// <summary>
        /// 工作项完成后调用（如：执行工作项完成后动作集等等）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workItem"></param>
        /// <param name="isInstantiating">是否示例化</param>
        internal void AfterWorkItemComplete(IRunningContext runningContext, ActivityExecutor workItem, bool isInstantiating)
        {
            // 执行工作项完成后动作集
        }

        #region 激活

        /// <summary>
        /// 执行激活
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <param name="isInstantiating"></param>
        protected override void ActivateImpl(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
        {
            ParticipantEvaluator participantEvaluator = new ParticipantEvaluator(this, instance);

            // 计算抄送人
            ListHashSet<DataKey> ccs = new ListHashSet<DataKey>();
            participantEvaluator.EvaluateCcs(runningContext, workflowRunner, ccs);

            // 加入抄送人
            foreach (DataKey dataKey in ccs)
            {
                string name = Inquiry.GetToken(runningContext, dataKey);

                ActivityCc cc = new ActivityCc()
                {
                    Id = Comb.NewComb(),
                    UserKey = dataKey,
                    UserName = name,
                    StartingAt = DateTimeUtil.Now()
                };

                instance.Ccs.Add(cc);
            }

            ManualWorkOrder _workOrder = WorkOrder;
            // 无处理人时，需要计算处理人
            if (instance.Executors.Count == 0)
            {
                // 计算处理人
                ListHashSet<DataKey> executors = new ListHashSet<DataKey>();
                participantEvaluator.EvaluateExecutors(runningContext, workflowRunner, executors);

                // 处理人为空
                if (executors.Count == 0)
                {
                    if (NobodyMeasure == ManualNobodyMeasure.Agree)
                    {
                        // 没有审批人时自动通过
                        instance.StartingAt = DateTimeOffset.Now;
                        instance.OnAgree();
                        instance.StatusDetail = runningContext.GetString(ManualNobodyMeasure.Agree);
                        // 提前返回，因为没有审批人
                        return;
                    }
                    else
                    {
                        // 没有审批人时转交管理员
                        foreach (DataKey dataKey in workflowRunner.WorkflowInstance.Admins)
                        {
                            ActivityExecutor admin = new ActivityExecutor()
                            {
                                Id = Comb.NewComb(),
                                CreatingAt = DateTimeUtil.Now(),
                                UserKey = dataKey,
                                UserName = Inquiry.GetToken(runningContext, dataKey),
                                Note = "审批人为空时自动转交"
                            };
                            // 加入到审批人
                            instance.Executors.Add(admin);
                        }
                        // 转交多个管理员时，采用并行方式
                        _workOrder = ManualWorkOrder.Concurrent;

                        // 没有审批人，状态设为待分派
                        if (instance.Executors.Count == 0)
                        {
                            instance.Status = ActivityInstanceStatus.Unallocated;
                            instance.StatusDetail = String.Format("节点“{0}”需要指定审批人", DisplayName.Get(runningContext));
                            // 待分派，提前结束
                            return;
                        }
                    }
                }
                else
                {
                    // 加入计算出的审批人
                    foreach (DataKey executorKey in executors)
                    {
                        string name = Inquiry.GetToken(runningContext, executorKey);

                        ActivityExecutor executor = new ActivityExecutor()
                        {
                            Id = Comb.NewComb(),
                            CreatingAt = DateTimeUtil.Now(),
                            UserKey = executorKey,
                            UserName = name
                        };

                        instance.Executors.Add(executor);
                    }
                }
            }

            // 处理审批人的激活
            bool first = true;
            foreach (ActivityExecutor executor in instance.Executors)
            {
                if (_workOrder == ManualWorkOrder.Sequential)
                {
                    // 顺序方式下，只激活第一个工作项，并发送消息通知参与人。
                    // 其余工作项不激活，也不发消息。
                    if (executor.IsActive && !executor.IsCompleted)
                    {
                        // 已有激活项，不再处理激活
                        break;
                    }

                    if (first)
                    {
                        // 激活第一项
                        executor.IsActive = true;
                        executor.StartingAt = DateTimeUtil.Now();
                        // 激活工作项时可发送通知
                        if (!isInstantiating)
                        {
                            // 通知
                        }
                    }
                    else
                    {
                        // 不激活
                        executor.StartingAt = DateTimeType.Default.MaxValue;
                    }
                }
                else
                {
                    // 并发方式下确保全部已激活
                    if (!executor.IsActive)
                    {
                        executor.IsActive = true;
                        executor.StartingAt = DateTimeUtil.Now();
                        // 激活工作项时可发送通知
                        if (!isInstantiating)
                        {
                            // 发送通知
                        }
                    }
                }

                if (first)
                {
                    first = false;
                }
            }

            instance.Status = ActivityInstanceStatus.Active;
            instance.StartingAt = DateTimeOffset.Now;
            instance.Note = null;

            // 执行活动激活后动作集
            //ActivityWorkItemActionAssemblyExecute(runningContext, context, instance, GetActivityActivatedActionAssemblySummary());
            // 执行工作项创建后动作集
            /*
            foreach (ActivityExecutor executor in instance.Executors)
            {
                WorkItemCreatedActionAssemblyExecute(runningContext, context, executor, GetWorkItemCreatedActionAssemblySummary());
            }*/

            // 注册活动时限，以便后台任务计划能够定时检查逾期的活动实例
            //ITimeLimitationService timeLimitationService = runningContext.Service<ITimeLimitationService>();
            //timeLimitationService.Register(runningContext, instance);
        }

        #endregion

        /// <summary>
        /// 节点结束
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        protected override void OnEnd(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            if (!Expression.IsNullOrEmpty(CompletedValidatingCondition))
            {
                ExpressionContext expressionContext = instance.CreateExpressionContext(runningContext); ;
                if (!CompletedValidatingCondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    string message = CompletedValidatingMessage.Build(runningContext, expressionContext);
                    if (string.IsNullOrEmpty(message))
                    {
                        message = $"流程“{workflowRunner.Workflow.DisplayName.Get(runningContext)}”的节点“{DisplayName.Get(runningContext)}”的结束验证失败，无法结束。";
                    }
                    throw new ValidatingException(message);
                }
            }

            //执行活动完成后的动作
            AfterActivityEnd(runningContext, workflowRunner, instance);
        }
    }
}
