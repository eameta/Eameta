using Ea.Collections;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ParticipantEvaluator
    {
        private readonly ManualActivity activity;
        private readonly ActivityInstance instance;

        /// <summary>
        /// 参与人计算器
        /// </summary>
        /// <param name="activity"></param>
        /// <param name="instance"></param>
        public ParticipantEvaluator(ManualActivity activity, ActivityInstance instance)
        {
            ArgumentValidation.CheckNull(nameof(activity), activity);
            ArgumentValidation.CheckNull(nameof(instance), instance);
            if (instance.ActivityId != activity.Id)
            {
                throw new ArgumentException(String.Empty);
            }

            this.activity = activity;
            this.instance = instance;
        }

        /// <summary>
        /// 估值计算处理人
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="results"></param>
        public void EvaluateExecutors(IRunningContext runningContext, WorkflowRunner workflowRunner, ListHashSet<DataKey> results)
        {
            bool bindedPrevious = false;

            /*
             * 处理采用与上一次节点实例相同的主办人，
             * 如果节点是第一次进入（即没有上一次节点）时，跳过本动作，使用标准方式计算。
             */
            if (activity.BindPreviousParticipants)
            {
                ActivityInstance last = instance.WorkflowInstance.Activities.FindLastCompleted(instance.ActivityId);
                if (last != null)
                {
                    foreach (ActivityExecutor executor in last.Executors)
                    {
                        results.Add(executor.UserKey);
                    }
                    bindedPrevious = results.Count > 0;
                }
            }

            // 已绑定上次的人员
            if (bindedPrevious)
            {
                return;
            }

            // 标准计算方式
            ExpressionContext expressionContext = instance.CreateExpressionContext(runningContext);
            foreach (ManualActivityParticipant participant in activity.Executors)
            {
                // 估值先决条件
                if (Expression.IsNullOrEmpty(participant.Precondition) || participant.Precondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    results.BatchAdd(participant.Evaluate(runningContext, workflowRunner, instance));
                }
            }

            // 已计算出处理人
            if (results.Count > 0)
            {
                return;
            }

            // 没有计算出处理人时，尝试计算替补人
            foreach (ManualActivityParticipant participant in activity.Alternates)
            {
                // 估值先决条件
                if (Expression.IsNullOrEmpty(participant.Precondition) || participant.Precondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    results.BatchAdd(participant.Evaluate(runningContext, workflowRunner, instance));
                }
            }
        }

        /// <summary>
        /// 估值计算抄送人
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="results"></param>
        public void EvaluateCcs(IRunningContext runningContext, WorkflowRunner workflowRunner, ListHashSet<DataKey> results)
        {
            bool bindedPrevious = false;

            /*
             * 处理采用与上一次节点实例相同的抄送人，
             * 如果节点是第一次进入（即没有上一次节点）时，跳过本动作，使用标准方式计算。
             */
            if (activity.BindPreviousParticipants)
            {
                ActivityInstance last = instance.WorkflowInstance.Activities.FindLastCompleted(instance.ActivityId);
                if (last != null)
                {
                    foreach (ActivityCc cc in last.Ccs)
                    {
                        results.Add(cc.UserKey);
                    }
                    bindedPrevious = results.Count > 0;
                }
            }

            // 已绑定上次的人员
            if (bindedPrevious)
            {
                return;
            }

            // 标准计算方式
            ExpressionContext expressionContext = instance.CreateExpressionContext(runningContext);
            foreach (ManualActivityParticipant participant in activity.Ccs)
            {
                // 估值先决条件
                if (Expression.IsNullOrEmpty(participant.Precondition) || participant.Precondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    results.BatchAdd(participant.Evaluate(runningContext, workflowRunner, instance));
                }
            }
        }
    }
}
