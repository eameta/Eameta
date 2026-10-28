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
using System.Reflection;
using System.Threading.Tasks;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Acting
{
    /// <summary>
    /// 动作基类
    /// </summary>
    public abstract class Action : SecondaryMetaModelWithCombIdentified
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private ActionSet parent;
        private ActionSet children;
        private ActionSet failTreatingActions;
        private ActionDataSources dataSources;

        private ExpressionResource expressionResource;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ActionSet Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ActionDataSources DataSources
        {
            get { return dataSources ??= new ActionDataSources() { Action = this }; }
            set
            {
                if (value != null)
                {
                    value.Action = this;
                }
                dataSources = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool DataSourcesEnableMultiple
        {
            get => true;
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

        /// <summary>
        /// 强制事务
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool ForceTransaction
        {
            get;
            set;
        }

        /// <summary>
        /// 子动作集
        /// </summary>
        public ActionSet Children
        {
            get { return children ?? SetChildren(new ActionSet()); }
            set
            {
                SetChildren(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetChildren(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(Children);
            }
            return children = value;
        }

        /// <summary>
        /// 动作失败处理
        /// </summary>
        public ActionFailTreating FailTreating
        {
            get;
            set;
        }

        /// <summary>
        /// 动作失败处理动作集
        /// </summary>
        public ActionSet FailTreatingActions
        {
            get { return failTreatingActions ?? SetFailTreatingActions(new ActionSet()); }
            set
            {
                SetFailTreatingActions(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetFailTreatingActions(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(FailTreatingActions);
            }
            return failTreatingActions = value;
        }

        /// <summary>
        /// 获取相对于给定动作集的层次索引数
        /// </summary>
        /// <param name="actionSet"></param>
        /// <returns></returns>
        public int GetRelativeLevelIndex(ActionSet actionSet)
        {
            if (actionSet == Parent)
            {
                return 0;
            }
            else
            {
                Action parentAction = Parent.ParentModel as Action;
                if (parentAction == null)
                {
                    return 0;
                }
                else
                {
                    return parentAction.GetRelativeLevelIndex(actionSet) + 1;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public ExpressionResource ExpressionResourceWithDataSources
        {
            get;
            private set;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            DataSources.Initialize(runningContext);
            InitializeSelf(runningContext);
            InitializeChildren(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InitializeSelf(IRunningContext runningContext)
        {
            if (Parent != null)
            {
                ExpressionResourceWithDataSources = Parent.ExpressionResourceWithDataSources;
            }
            else
            {
                ExpressionResourceWithDataSources = ParentModel.ExpressionResource;
            }
            if (!DataSources.IsEmpty)
            {
                ExpressionResourceWithDataSources = DataSources.Prepare(runningContext, ExpressionResourceWithDataSources);
            }

            expressionResource = new ExpressionResource(ExpressionResourceWithDataSources);
            if (this is IMetaModelEasyExpressionResource)
            {
                expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext));
            }
            expressionResource.Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InitializeChildren(IRunningContext runningContext)
        {
            if (Children != null)
            {
                Children.Initialize(runningContext);
            }
        }

        #endregion

        /// <summary>
        /// 是否是异步动作，默认为false，即同步动作
        /// </summary>
        public virtual bool IsAsync
        {
            get;
        } = false;

        #region 执行

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        public void Execute(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (runningContext.IsInTransaction || !ForceTransaction)
            {
                DoExecute(runningContext, expressionContext);
            }
            else
            {
                // 强制事务但当前不在事务中，自动创建一个事务来执行
                using (ITransactionalRunningContext trc = runningContext.BeginTransaction("Auto transaction for executing action."))
                {
                    DoExecute(trc, expressionContext);
                    trc.CommitTransaction();
                }
            }
        }

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        private void DoExecute(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (Logger.IsDebugEnabled)
            {
                Logger.DebugFormat("Execute action: {0}.", ModelComment ?? Plain.Serialize(Id));
            }

            if (!Expression.IsNullOrEmpty(Precondition) && !Precondition.Evaluate<bool>(runningContext, expressionContext))
            {
                // 不满足先决条件，跳过
                return;
            }

            try
            {
                if (DataSources.IsMultiple)
                {
                    // 多数据
                    foreach (ExpressionContext eachOneExpressionContext in DataSources.CreateMultiple(runningContext, expressionContext))
                    {
                        ExecuteImpl(runningContext, eachOneExpressionContext);
                    }

                }
                else
                {
                    // 单数据
                    expressionContext = DataSources.Prepare(runningContext, expressionContext);
                    ExecuteImpl(runningContext, expressionContext);
                }
            }
            catch (Exception ex)
            {
                switch (FailTreating)
                {
                    case ActionFailTreating.Ignore:
                        // 忽略错误
                        Logger.Info(this, "执行动作时发生异常，处理方式：忽略错误。", ex);
                        break;

                    case ActionFailTreating.IgnoreStead:
                        // 忽略错误并执行替代动作
                        Logger.Info(this, "执行动作时发生异常，处理方式：忽略错误并执行替代动作。", ex);
                        ExecuteFailTreatingActionsImpl(runningContext, expressionContext);
                        break;

                    case ActionFailTreating.Break:
                        // 中断
                        Logger.Error(this, "执行动作时发生异常，处理方式：中断。", ex);
                        throw;

                    case ActionFailTreating.BreakStead:
                        // 中断并执行替代动作
                        Logger.Error(this, "执行动作时发生异常，处理方式：中断并执行替代动作。", ex);
                        ExecuteFailTreatingActionsImpl(runningContext, expressionContext);
                        throw;
                }
            }
        }

        /// <summary>
        /// 执行本身动作
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected abstract void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext);

        /// <summary>
        /// 执行子动作集
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected virtual void ExecuteChildrenImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Children?.Execute(runningContext, expressionContext);
        }

        /// <summary>
        /// 执行子动作集
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected virtual void ExecuteFailTreatingActionsImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (FailTreating == ActionFailTreating.IgnoreStead || FailTreating == ActionFailTreating.BreakStead)
            {
                FailTreatingActions?.Execute(runningContext, expressionContext);
            }
        }

        #endregion

        #region 异步执行

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public async Task ExecuteAsync(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (Logger.IsDebugEnabled)
            {
                Logger.DebugFormat("Execute action: {0}.", ModelComment ?? Plain.Serialize(Id));
            }

            if (!Expression.IsNullOrEmpty(Precondition) && !Precondition.Evaluate<bool>(runningContext, expressionContext))
            {
                // 不满足先决条件，跳过
                return;
            }

            try
            {
                if (DataSources.IsMultiple)
                {
                    // 多数据
                    foreach (ExpressionContext eachOneExpressionContext in DataSources.CreateMultiple(runningContext, expressionContext))
                    {
                        await ExecuteAsyncImpl(runningContext, eachOneExpressionContext);
                    }

                }
                else
                {
                    // 单数据
                    expressionContext = DataSources.Prepare(runningContext, expressionContext);
                    await ExecuteAsyncImpl(runningContext, expressionContext);
                }
            }
            catch (Exception ex)
            {
                switch (FailTreating)
                {
                    case ActionFailTreating.Ignore:
                        // 忽略错误
                        Logger.Info(this, "执行动作时发生异常，处理方式：忽略错误。", ex);
                        break;

                    case ActionFailTreating.IgnoreStead:
                        // 忽略错误并执行替代动作
                        Logger.Info(this, "执行动作时发生异常，处理方式：忽略错误并执行替代动作。", ex);
                        await ExecuteFailTreatingActionsAsyncImpl(runningContext, expressionContext);
                        break;

                    case ActionFailTreating.Break:
                        // 中断
                        Logger.Error(this, "执行动作时发生异常，处理方式：中断。", ex);
                        throw;

                    case ActionFailTreating.BreakStead:
                        // 中断并执行替代动作
                        Logger.Error(this, "执行动作时发生异常，处理方式：中断并执行替代动作。", ex);
                        await ExecuteFailTreatingActionsAsyncImpl(runningContext, expressionContext);
                        throw;
                }
            }
        }

        /// <summary>
        /// 执行本身动作
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected virtual async Task ExecuteAsyncImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            await Task.Run(() => ExecuteImpl(runningContext, expressionContext))
                .ConfigureAwait(false);
        }

        /// <summary>
        /// 执行子动作集
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected virtual async Task ExecuteChildrenAsyncImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            await Children?.ExecuteAsync(runningContext, expressionContext);
        }

        /// <summary>
        /// 执行子动作集
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected virtual async Task ExecuteFailTreatingActionsAsyncImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (FailTreating == ActionFailTreating.IgnoreStead || FailTreating == ActionFailTreating.BreakStead)
            {
                await FailTreatingActions?.ExecuteAsync(runningContext, expressionContext);
            }
        }

        #endregion

        #region 模型相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return new SecondaryMetaModelPathSegment(nameof(ActionSet.Actions), Plain.Serialize(Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return ModelComment ?? base.InnerGetDesigningDisplayName(runningContext);
        }

        #endregion
    }
}