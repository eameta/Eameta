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

using Ea.Authorization;
using Ea.Data;
using Ea.Data.Filling;
using Ea.Expressive;
using Ea.SysTasking;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Acting
{
    /// <summary>
    /// 预定义行为动作
    /// </summary>
    [UsualMetaModel]
    [MetaModelRequires(typeof(PredefinedActionSet))]
    [XmlSerializable]
    [GuidAttribute("0ca88803-70c3-4898-beac-cab9b5c5152d")] //0388a80cc3709848beaccab9b5c5152d
    public sealed class PredefinedBehaviorAction : Action
    {
        private DataResourceMapping dataResourceMapping;

        /// <summary>
        /// 是否异步
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsAsynchronous
        {
            get;
            set;
        }

        /// <summary>
        /// 运行时机（同步时有效）
        /// </summary>
        [XmlIgnoreValue(ActionInvokingMoment.Immediately)]
        public ActionInvokingMoment InvokingMoment
        {
            get;
            set;
        } = ActionInvokingMoment.Immediately;

        /// <summary>
        /// 任务启动时机
        /// </summary>
        [XmlIgnoreValue(TaskBeginMoment.TransactionEnd)]
        public TaskBeginMoment TaskBeginMoment
        {
            get;
            set;
        } = TaskBeginMoment.TransactionEnd;

        /// <summary>
        /// 延迟时长（单位秒，异步时有效）
        /// </summary>
        public Expression InvokingDelay
        {
            get;
            set;
        }

        /// <summary>
        /// 只执行一次（同步或异步皆有效）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool OnlyOne
        {
            get;
            set;
        }

        /// <summary>
        /// 运行时唯一标识（同步且只执行一次或异步且限制方式不为无时适用）
        /// </summary>
        public Expression RunningIdentity
        {
            get;
            set;
        }

        #region 预定义行为及数据资源映射

        /// <summary>
        /// 预定义行为标识
        /// </summary>
        public Comb PredefinedBehaviorId
        {
            get;
            set;
        }

        /// <summary>
        /// 预定义行为
        /// </summary>
        [XmlIgnore]
        public PredefinedBehavior PredefinedBehavior
        {
            get;
            private set;
        }

        /// <summary>
        /// 数据资源映射，将当前表达式上下文转换为预定义行为的表达式上下文
        /// </summary>
        public DataResourceMapping DataResourceMapping
        {
            get
            {
                if (dataResourceMapping == null)
                {
                    dataResourceMapping = new DataResourceMapping();
                    AfterSetDataResourceMapping(dataResourceMapping);
                }
                return dataResourceMapping;
            }
            set
            {
                dataResourceMapping = value;
                if (value != null)
                {
                    AfterSetDataResourceMapping(value);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        private void AfterSetDataResourceMapping(DataResourceMapping value)
        {
            value.PropertyName = nameof(DataResourceMapping);
            value.SetParentMetaModel(this);
        }

        #endregion

        /// <summary>
        /// 最大重试次数
        /// </summary>
        public Expression MaxRetryCount
        {
            get;
            set;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);

            ArgumentValidation.CheckEmpty(nameof(PredefinedBehaviorId), PredefinedBehaviorId);
            PredefinedBehavior = runningContext.Service<IPredefinedBehaviorService>().Get(PredefinedBehaviorId);
        }

        #endregion

        #region 执行

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            string runningIdentity = Id.ToString();
            if (!Expression.IsNullOrEmpty(RunningIdentity))
            {
                // 只执行一次，需要计算唯一标识用于确保唯一
                runningIdentity = RunningIdentity.Evaluate<string>(runningContext, expressionContext);
            }

            if (IsAsynchronous)
            {
                // 异步方式，用任务方式执行
                // 确保只执行一次
                if (!OnlyOne || !runningContext.IsExecuted(runningIdentity))
                {
                    ExecuteTask(runningContext, expressionContext);
                }
                return;
            }


            // 同步方式
            if (InvokingMoment == ActionInvokingMoment.Immediately)
            {
                // 立即执行
                ExecuteImmediately(runningContext, expressionContext, runningIdentity);
            }
            else if (InvokingMoment == ActionInvokingMoment.Sequence)
            {
                // 后继（加入当前根命令后继命令中）
                ICommand rootCommand = runningContext.GetRootExecuting();
                if (rootCommand == null)
                {
                    // 找不到根命令，则降级为立即执行
                    ExecuteImmediately(runningContext, expressionContext, runningIdentity);
                }
                else
                {
                    // 加入到后继子命令中
                    if (OnlyOne)
                    {
                        // 确保只执行一次
                        if (!runningContext.IsExecuted(runningIdentity) && !rootCommand.ContainsSubsequence(runningIdentity))
                        {
                            rootCommand.AddSubsequence(new WrapCommand() { ExpressionContext = expressionContext, Action = this });
                        }
                    }
                    else
                    {
                        // 不检测唯一问题
                        rootCommand.AddSubsequence(new WrapCommand() { ExpressionContext = expressionContext, Action = this });
                    }
                }
            }

            // 执行后面的子动作集
            ExecuteChildrenImpl(runningContext, expressionContext);
        }

        /// <summary>
        /// 异步任务方式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        private void ExecuteTask(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            // 创建任务
            Comb taskId = Comb.NewComb();
            SysTaskInstance taskInstance = new SysTaskInstance()
            {
                Id = taskId,
                BehaviorId = PredefinedBehaviorId,
                UserKey = Principal.Current.Identity.UserKey
            };
            // 最大重试次数
            if (!Expression.IsNullOrEmpty(MaxRetryCount))
            {
                int maxRetryCount = MaxRetryCount.Evaluate<int>(runningContext, expressionContext);
                if (maxRetryCount > 0)
                {
                    taskInstance.MaxRetryCount = maxRetryCount;
                }
            }
            // 载荷数据
            ExpressionContext mappedExpressionContext = new ExpressionContext(expressionContext, DataResourceMapping);
            taskInstance.Payload = PredefinedBehavior.SourceDeclaration.CollectValues(runningContext, mappedExpressionContext);
            // 延迟执行
            double invokingDelaySeconds = 0d;
            if (!Expression.IsNullOrEmpty(InvokingDelay))
            {
                invokingDelaySeconds = InvokingDelay.Evaluate<double>(runningContext, expressionContext);
                taskInstance.NextRunTime = DateTimeUtil.PreciseNowUtc().AddSeconds(invokingDelaySeconds);
            }

            // 登记任务
            runningContext.Service<ISysTaskService>().Create(runningContext, taskInstance);

            // 异步执行
            switch (TaskBeginMoment)
            {
                case TaskBeginMoment.TransactionEnd:
                    // 事务后执行
                    runningContext.TranscationEnd(new SysTaskCommand(taskId));
                    break;

                case TaskBeginMoment.Defer:
                    // 延时执行，不需要在这里执行
                    break;
            }

            // 执行后面的子动作集
            ExecuteChildrenImpl(runningContext, expressionContext);
        }

        /// <summary>
        /// 立即执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="runningIdentity"></param>
        private void ExecuteImmediately(IRunningContext runningContext, ExpressionContext expressionContext, string runningIdentity)
        {
            expressionContext = new ExpressionContext(expressionContext, DataResourceMapping);

            if (OnlyOne)
            {
                // 确保只执行一次
                if (!runningContext.IsExecuted(runningIdentity))
                {
                    PredefinedBehavior.Execute(runningContext, expressionContext);
                }
            }
            else
            {
                // 不检测唯一问题
                PredefinedBehavior.Execute(runningContext, expressionContext);
            }
        }

        #endregion

        #region 命令封装（同步适用）

        /// <summary>
        /// 
        /// </summary>
        private sealed class WrapCommand: AbstractCommand
        {
            /// <summary>
            /// 
            /// </summary>
            public ExpressionContext ExpressionContext
            {
                get;
                set;
            }

            /// <summary>
            /// 
            /// </summary>
            public PredefinedBehaviorAction Action
            {
                get;
                set;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <exception cref="NotImplementedException"></exception>
            protected override void Execute()
            {
                ExpressionContext expressionContext = new ExpressionContext(ExpressionContext, Action.DataResourceMapping);
                Action.PredefinedBehavior.Execute(RunningContext, expressionContext);
            }
        }

        #endregion
    }
}
