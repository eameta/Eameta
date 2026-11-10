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
using Ea.Workflowing.Runtime;
using Ea.Xml;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    [Obsolete]
    [XmlSerializable]
    [GuidAttribute("92d77403-6795-4869-bc38-c0b84be4ba89")] //0374d79295676948bc38c0b84be4ba89
    public sealed class JoinActivity: AbstractAutomaticActivity
    {
        /// <summary>
        /// 
        /// </summary>
        public override ActivityType Type => ActivityType.Join;

        /// <summary>
        /// 是否可激活，及所有正向前驱活动实例是否全部完成
        /// </summary>
        /// <remarks>
        /// 判断所有前驱正向活动是否全部到达
        /// </remarks>
        /// <param name="activityInstance">活动实例</param>
        /// <param name="invokingAfferent"></param>
        /// <returns></returns>
        public bool IsActivable(ActivityInstance activityInstance, Transition invokingAfferent)
        {
            // 无任何前驱活动实例时，不激活
            if (activityInstance.PreviousInstances.Count == 0)
            {
                return false;
            }

            // 直接前驱活动全部到达
            if (activityInstance.PreviousInstances.Count == Parent.Transitions.GetAfferents(activityInstance.ActivityId).Count)
            {
                return true;
            }

            // 直接前驱活动至少有一个到达，且所有直接+间接前驱活动对应的实例都已结束或到达
            IDictionary<Comb, Activity> allPrevious = FindAllPrevious();
            foreach (ActivityInstance previousActivityInstance in activityInstance.WorkflowInstance.Activities)
            {
                if (previousActivityInstance.Status == ActivityInstanceStatus.Done)
                {
                    continue;
                }

                // 尚有前驱节点未到达
                if (allPrevious.ContainsKey(previousActivityInstance.ActivityId))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private IDictionary<Comb, Activity> FindAllPrevious()
        {
            Dictionary<Comb, Activity> previouses = new Dictionary<Comb, Activity>();
            FindAllPrevious(this, previouses);
            return previouses;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="current"></param>
        /// <param name="previouses"></param>
        private void FindAllPrevious(Activity current, Dictionary<Comb, Activity> previouses)
        {
            foreach (Transition transition in current.Parent.Transitions)
            {
                if (transition.ToActivityId != current.Id)
                {
                    continue;
                }

                if (previouses.ContainsKey(transition.FromActivityId))
                {
                    continue;
                }

                previouses.Add(transition.FromActivityId, transition.FromActivity);
                FindAllPrevious(transition.FromActivity, previouses);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <param name="isInstantiating"></param>
        protected override void OnExecute(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
        {
            instance.StartingAt = DateTimeOffset.Now;
            instance.OnComplete();
        }
    }
}
