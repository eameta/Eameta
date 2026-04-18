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

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class TransitionRunner
    {
        private readonly WorkflowRunner workflowRunner;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="workflowRunner"></param>
        internal TransitionRunner(WorkflowRunner workflowRunner)
        {
            this.workflowRunner = workflowRunner;
        }

        /// <summary>
        /// 
        /// </summary>
        private WorkflowRunner WorkflowRunner
        {
            get { return workflowRunner; }
        }

        /// <summary>
        /// 
        /// </summary>
        private Workflow Workflow
        {
            get { return WorkflowRunner.Workflow; }
        }

        /// <summary>
        /// 
        /// </summary>
        private ActivityRunner ActivityRunner
        {
            get { return WorkflowRunner.ActivityRunner; }
        }

        /// <summary>
        /// 根据指定活动实例的流入转移情况，符合条件则激活指定的活动实例
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="activityInstance"></param>
        /// <param name="invokingAfferent"></param>
        /// <param name="isInstantiating"></param>
        public void TryActivate(IRunningContext runningContext, ActivityInstance activityInstance, Transition invokingAfferent, bool isInstantiating)
        {
            // 判断汇聚活动是否符合激活条件
            JoinActivity joinActivity = activityInstance.Activity as JoinActivity;
            if (joinActivity != null)
            {
                if(!joinActivity.IsActivable(activityInstance, invokingAfferent))
                {
                    return;
                }
            }

            ActivityRunner.Activate(runningContext, activityInstance, isInstantiating);
        }

        /// <summary>
        /// 计算指定活动实例的所有流出转移
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="activityInstance"></param>
        /// <param name="isInstantiating"></param>
        public void EvaluateEfferents(IRunningContext runningContext, ActivityInstance activityInstance, bool isInstantiating)
        {
            // 并发时，尝试使能每一条连接弧
            // 非并发时，当使能到一条有效连接弧时，就停止
            // 不管并发与否，都暂时忽略缺省连接弧，仅当没有找到任何非缺省连接弧时，才启用缺省连接弧
            bool isConcurrent = activityInstance.Activity.IsConcurrentTransiting();

            int evaluated = 0;
            List<Transition> otherwiseTransitions = new List<Transition>();

            if (isConcurrent)
            {
                // 并发时，使能每一条连接弧
                foreach (Transition transition in activityInstance.Activity.Transitions)
                {
                    if (transition is OtherwiseTransition)
                    {
                        otherwiseTransitions.Add(transition);
                        continue;
                    }

                    if (EvaluateEfferent(runningContext, activityInstance, transition, isInstantiating))
                    {
                        evaluated++;
                    }
                }
            }
            else
            {
                // 非并发时，仅估值
                foreach (Transition transition in activityInstance.Activity.Transitions)
                {
                    if (transition is OtherwiseTransition)
                    {
                        otherwiseTransitions.Add(transition);
                        continue;
                    }

                    if (EvaluateEfferent(runningContext, activityInstance, transition, isInstantiating))
                    {
                        evaluated++;
                        break;
                    }
                }
            }


            // 计算所有缺省连接弧
            if (evaluated == 0 && otherwiseTransitions.Count > 0)
            {
                foreach (Transition transition in otherwiseTransitions)
                {
                    // 无需判断条件，使能所有缺省转移转移（目标活动实例生成）
                    WorkflowRunner.ActivityRunner.EnsureToInstance(runningContext, transition, activityInstance, isInstantiating);
                    if (!isConcurrent)
                    {
                        // 非并发时，仅使能一条连接弧
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// 计算转移是否使能，如果使能，则确保目标活动实例生成。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="activityInstance">上一活动状态</param>
        /// <param name="efferent"></param>
        /// <param name="isInstantiating"></param>
        /// <returns>如使能则返回 true，否则返回 false。</returns>
        private bool EvaluateEfferent(IRunningContext runningContext, ActivityInstance activityInstance, Transition efferent, bool isInstantiating)
        {
            if (!EvaluateCondition(runningContext, activityInstance, efferent))
            {
                return false;
            }

            WorkflowRunner.ActivityRunner.EnsureToInstance(runningContext, efferent, activityInstance, isInstantiating);
            return true;
        }

        /// <summary>
        /// 计算连接弧上的条件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="previousInstance"></param>
        /// <param name="transition"></param>
        /// <returns></returns>
        private bool EvaluateCondition(IRunningContext runningContext, ActivityInstance previousInstance, Transition transition)
        {
            // 无条件转移
            if (transition is UnconditionalTransition)
            {
                return true;
            }

            ConditionalTransition conditional = (ConditionalTransition) transition;

            // 计算条件
            return conditional.Condition.Evaluate<bool>(runningContext, previousInstance.CreateExpressionContext(runningContext));
        }
    }
}