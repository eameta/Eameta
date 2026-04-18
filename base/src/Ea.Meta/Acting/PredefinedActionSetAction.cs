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

using Ea.Data;
using Ea.Data.Filling;
using Ea.Expressive;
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
    /// 预定义动作集动作
    /// </summary>
    [UsualMetaModel]
    [MetaModelRequires(typeof(PredefinedActionSet))]
    [XmlSerializable]
    [GuidAttribute("0ca88803-70c3-4898-beac-cab9b5c5152d")] //0388a80cc3709848beaccab9b5c5152d
    public sealed class PredefinedActionSetAction : Action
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
        /// 采用事务
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool IsTransaction
        {
            get;
            set;
        } = true;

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

        /// <summary>
        /// 延迟时长（单位秒，异步时有效）
        /// </summary>
        public Expression InvokingDelay
        {
            get;
            set;
        }

        /// <summary>
        /// 限制方式（异步时有效）
        /// </summary>
        [XmlIgnoreValue(ActionLimitType.None)]
        public ActionLimitType LimitType
        {
            get;
            set;
        } = ActionLimitType.None;

        /// <summary>
        /// 限制延时（单位秒，限制方式为Debounc或Throttling时有效）
        /// </summary>
        public Expression LimitDelay
        {
            get;
            set;
        }

        /// <summary>
        /// 预定义动作集标识
        /// </summary>
        public Comb PredefinedActionSetId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public PredefinedActionSet PredefinedActionSet
        {
            get;
            private set;
        }

        /// <summary>
        /// 数据资源映射，将当前表达式上下文转换为预定义动作集的表达式上下文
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

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);

            ArgumentValidation.CheckEmpty(nameof(PredefinedActionSetId), PredefinedActionSetId);
            PredefinedActionSet = runningContext.Service<IPredefinedActionSetService>().Get(PredefinedActionSetId);
        }

        #endregion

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

            if (!IsAsynchronous)
            {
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
                return;
            }

            // 异步动作应先记录，然后再执行
            // 

            double invokingDelaySeconds = 0d;
            if (!Expression.IsNullOrEmpty(InvokingDelay))
            {
                invokingDelaySeconds = InvokingDelay.Evaluate<double>(runningContext, expressionContext);
            }
            TimeSpan invokingDelay = TimeSpan.FromSeconds(invokingDelaySeconds);

            if (LimitType == ActionLimitType.None)
            {
                // 无限制
                throw new NotImplementedException();
            }
            else if (LimitType == ActionLimitType.Debounce)
            {
                // 防抖
                throw new NotImplementedException();
            }
            else if (LimitType == ActionLimitType.Throttling)
            {
                // 限流
                throw new NotImplementedException();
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
                    PredefinedActionSet.ActionSet.Execute(runningContext, expressionContext);
                }
            }
            else
            {
                // 不检测唯一问题
                PredefinedActionSet.ActionSet.Execute(runningContext, expressionContext);
            }
        }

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
            public PredefinedActionSetAction Action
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
                Action.PredefinedActionSet.ActionSet.Execute(RunningContext, expressionContext);
            }
        }

        #endregion
    }
}
