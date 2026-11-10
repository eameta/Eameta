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
using Ea.Xml;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(ActivityInstance), true)]
    public sealed class ActivityInstanceCollection : IEnumerable<ActivityInstance>, IXmlEnumerable
    {
        private readonly WorkflowInstance owner;
        private readonly Dictionary<Comb, ActivityInstance> dictionary = new Dictionary<Comb, ActivityInstance>();
        private readonly List<ActivityInstance> list = new List<ActivityInstance>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal ActivityInstanceCollection(WorkflowInstance owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActivityInstance Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="activityInstance"></param>
        public void Add(ActivityInstance activityInstance)
        {
            ArgumentValidation.CheckNull(nameof(activityInstance), activityInstance);
            OnAdd(activityInstance);
            dictionary.Add(activityInstance.Id, activityInstance);
            list.Add(activityInstance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="activityInstance"></param>
        private void OnAdd(ActivityInstance activityInstance)
        {
            activityInstance.WorkflowInstance = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((ActivityInstance)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            ActivityInstance instance;
            if (dictionary.TryGetValue(id, out instance))
            {
                list.Remove(instance);
                return dictionary.Remove(id);
            }
            return false;
        }

        /// <summary>
        /// 找到最近一个已完成的活动实例
        /// </summary>
        /// <param name="activityId"></param>
        /// <returns></returns>
        public ActivityInstance FindLastCompleted(Comb activityId)
        {
            return list.FindLast(instance =>
            {
                return instance.Status == ActivityInstanceStatus.Done && instance.ActivityId == activityId;
            });
        }


        /// <summary>
        /// 找出分派的活动实例
        /// </summary>
        /// <param name="userKey"></param>
        /// <returns></returns>
        public ActivityInstance FindUnallocated(DataKey userKey)
        {
            return list.FirstOrDefault(instance =>
            {
                return instance.Status == ActivityInstanceStatus.Unallocated && instance.Assigners.Contains(userKey);
            }, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="activityInstance"></param>
        /// <returns></returns>
        internal int IndexOf(ActivityInstance activityInstance)
        {
            return list.IndexOf(activityInstance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<ActivityInstance> IEnumerable<ActivityInstance>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}
