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
using System.Linq;
using System.Reflection;
using Ea.Data;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Json;
using Ea.Meta;
using Ea.Workflowing.Properties;
using Ea.Workflowing.Runtime;
using Ea.Xml;

namespace Ea.Workflowing
{
    /// <summary>
    /// 节点
    /// </summary>
    public abstract class Activity : SecondaryMetaModelWithDisplayNameCombIdentified
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private TransitionCollection transitions;
        private Workflow parent;

        private ExpressionResource expressionResource;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Workflow Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
                if (value != null)
                {
                    value.ClearTransitionCache();
                }
            }
        }

        /// <summary>
        /// 类型
        /// </summary>
        public abstract ActivityType Type
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override MetaMultilingualText CreateDisplayName()
        {
            return base.CreateDisplayName().AddCandidate(GetDisplayNameCandidate());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual MultilingualText GetDisplayNameCandidate()
        {
            return new ObjectMultilingualText(GetType());
        }

        /// <summary>
        /// 并发流出
        /// </summary>
        public virtual bool IsConcurrentTransiting()
        {
            return false;
        }

        /// <summary>
        /// 转移集合
        /// </summary>
        public TransitionCollection Transitions
        {
            get => transitions ??= new TransitionCollection(this);
        }

        /// <summary>
        /// 
        /// </summary>
        internal void ClearTransitionCache()
        {
            Parent?.ClearTransitionCache();
        }

        /// <summary>
        /// 节点是否有入弧
        /// </summary>
        /// <returns></returns>
        public bool HasAfferent()
        {
            return Parent.Transitions.GetAfferents(Id).Count > 0;
        }

        /// <summary>
        /// 是否为汇聚节点（即有2条及以上入弧）
        /// </summary>
        /// <returns></returns>
        public bool IsJoin()
        {
            return Parent.Transitions.GetAfferents(Id).Count > 1;
        }

        /// <summary>
        /// 是否为分叉节点
        /// </summary>
        /// <returns></returns>
        public bool IsSplit()
        {
            return Transitions.Count > 1;
        }

        /// <summary>
        /// 是否为人工节点
        /// </summary>
        /// <returns></returns>
        public bool IsManual()
        {
            return Type == ActivityType.Manual
                || Type == ActivityType.PreManual
                || Type == ActivityType.PostManual;
        }

        /// <summary>
        /// 错误信息
        /// </summary>
        /// <returns></returns>
        [XmlIgnore]
        public virtual string Error
        {
            get;
            protected set;
        }

        #region 从当前节点向下查找汇聚节点，仅用于分支节点，非分支节点返回空

        /// <summary>
        /// 从当前节点向下查找汇聚节点，仅用于分支节点，非分支节点返回空
        /// </summary>
        /// <returns></returns>
        public Activity FindJoin()
        {
            if (!IsSplit())
            {
                return null;
            }

            return RecusiveFindJoin(Transitions.First().ToActivity, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="activity"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        private static Activity RecusiveFindJoin(Activity activity, int level)
        {
            if (activity.IsJoin())
            {
                if (level == 0)
                {
                    return activity;
                }
            }
            else if (activity.IsSplit())
            {
                return RecusiveFindJoin(activity.Transitions.First().ToActivity, level + 1);
            }

            // 继续向下找
            foreach (Transition transition in activity.Transitions)
            {
                Activity result = RecusiveFindJoin(transition.ToActivity, level);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transitionType"></param>
        /// <returns></returns>
        public bool CanAddTransition(Type transitionType)
        {
            if (Transitions.Any(transition => transition is UnconditionalTransition))
            {
                // 有无条件连接时，不允许有其它任何连接
                return false;
            }

            if (Transitions.Any(transition => transition is OtherwiseTransition))
            {
                // 有缺省连接时，只支持条件连接
                return transitionType == typeof(ConditionalTransition);
            }

            if (Transitions.Any(transition => transition is ConditionalTransition))
            {
                // 有条件连接时，只支持条件连接和缺省连接
                return transitionType == typeof(ConditionalTransition)
                    || transitionType == typeof(OtherwiseTransition);
            }

            return transitionType != typeof(OtherwiseTransition);
        }

        #region 表达式相关

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource;

        /// <summary>
        /// 开始时间
        /// </summary>
        public DataItemResource StartingAt
        {
            get;
            private set;
        }

        /// <summary>
        /// 完成时间
        /// </summary>
        public DataItemResource CompletedAt
        {
            get;
            private set;
        }

        /// <summary>
        /// 处理表达式上下文（加入参数值等内容）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="activityInstance"></param>
        /// <param name="expressionContext"></param>
        internal virtual void ProcessExpressionContext(IRunningContext runningContext, ActivityInstance activityInstance, ExpressionContext expressionContext)
        {
            expressionContext.Parameters.Set(StartingAt.GlobalName, activityInstance.StartingAt);
            expressionContext.Parameters.Set(CompletedAt.GlobalName, activityInstance.CompletedAt);
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parameters"></param>
        protected virtual void PrepareParameters(IRunningContext runningContext, ICollection<string> parameters)
        {
            StartingAt = DataItemResource.Create<DateTimeOffset>(false, Id, nameof(StartingAt))
                .AddDisplayName((rc) => string.Format(Resources.PropertyRes_Ea_Workflowing_Activity_StartingAt, DisplayName.Get(rc)));
            parameters.Add(nameof(StartingAt));

            CompletedAt = DataItemResource.Create<DateTimeOffset>(false, Id, nameof(CompletedAt))
                .AddDisplayName((rc) => string.Format(Resources.PropertyRes_Ea_Workflowing_Activity_CompletedAt, DisplayName.Get(rc)));
            parameters.Add(nameof(CompletedAt));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void Initialize(IRunningContext runningContext)
        {
            expressionResource = new ExpressionResource(Parent.ExpressionResource);
            // 加入节点参数
            List<string> parameters = new List<string>();
            PrepareParameters(runningContext, parameters);
            expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, null, parameters.ToArray()));

            foreach(Transition transition in Transitions)
            {
                transition.InternalInitialize(runningContext);
            }
        }

        #endregion

        #region 激活

        /// <summary>
        /// 激活
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <param name="isInstantiating">示例化运行</param>
        public void Activate(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
        {
            if (Logger.IsDebugEnabled && !isInstantiating)
            {
                Logger.DebugFormat("Activate activity: {0}.", DisplayName.Get(runningContext) ?? Plain.Serialize(Id));
            }

            instance.OnActive();
            ActivateImpl(runningContext, workflowRunner, instance, isInstantiating);
        }

        /// <summary>
        /// 激活实现
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <param name="isInstantiating">示例化运行</param>
        protected virtual void ActivateImpl(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
        {
        }

        #endregion

        /// <summary>
        /// 执行节点实例
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance">活动实例</param>
        /// <param name="isInstantiating">是否示例化</param>
        public void Execute(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(instance), instance);

            if (instance.ActivityId != Id)
            {
                throw new ArgumentException("实例必须是当前定义的实例。");
            }

            OnExecute(runningContext, workflowRunner, instance, isInstantiating);
        }

        /// <summary>
        /// 执行活动实例时的处理方法（派生类重载本方法，执行自定义动作）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <param name="isInstantiating">是否示例化</param>
        protected virtual void OnExecute(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
        {
        }

        #region 模型相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(Workflow.Activities), Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return DisplayName.Get(runningContext) ?? base.InnerGetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnDeleting(IRunningContext runningContext)
        {
            base.OnDeleting(runningContext);
            ProcessTransitionsOnDelete();
        }

        /// <summary>
        /// 
        /// </summary>
        private void ProcessTransitionsOnDelete()
        {
            if (IsJoin() && IsSplit())
            {
                throw new WorkflowException("不能删除节点，因为当前节点同时是分叉和汇聚节点。");
            }

            Workflow workflow = Parent;

            if (Transitions.Count == 0)
            {
                // 当前节点没有出弧
                // 删除所有指向当前节点的连接
                foreach (Transition afferentTransition in workflow.Transitions.GetAfferents(Id))
                {
                    afferentTransition.Parent.Transitions.Remove(afferentTransition.Id);
                }
            }
            else if (Transitions.Count == 1)
            {
                // 当前节点有唯一出弧
                Activity next = Transitions.First().ToActivity;
                // 所有指向当前节点的连接转为指向下一节点
                foreach (Transition afferentTransition in workflow.Transitions.GetAfferents(Id))
                {
                    afferentTransition.ToActivityId = next.Id;
                }
            }
            else
            {
                // 当前节点有多个出弧
                // 有唯一的前驱节点，这个前驱节点继承当前节点的所有出弧
                Activity previous = workflow.Transitions.GetAfferents(Id).First().Parent;
                List<Transition> transitions = Transitions.ToList();
                Transitions.Clear();
                previous.Transitions.Clear();
                previous.Transitions.AddRange(transitions);
            }

        }

        #endregion
    }
}