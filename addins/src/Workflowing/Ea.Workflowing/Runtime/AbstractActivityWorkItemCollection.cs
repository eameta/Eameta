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
using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(ActivityWorkItem), true)]
    public abstract class AbstractActivityWorkItemCollection<T>: AbstractActivityWorkItemCollection, IEnumerable<T>, IXmlEnumerable where T: ActivityWorkItem
    {
        private readonly Dictionary<Comb, T> idMap = new Dictionary<Comb, T>();
        private readonly Dictionary<DataKey, T> personKeyMap = new Dictionary<DataKey, T>();
        private readonly List<T> list = new List<T>();
        private readonly List<T> removed = new List<T>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="activityInstance"></param>
        /// <param name="propertyName"></param>
        protected AbstractActivityWorkItemCollection(ActivityInstance activityInstance, string propertyName)
        {
            ActivityInstance = activityInstance;
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public T Get(Comb id)
        {
            return idMap[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public T Get(DataKey dataKey)
        {
            return personKeyMap[dataKey];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(DataKey dataKey, out T item)
        {
            return personKeyMap.TryGetValue(dataKey, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out T item)
        {
            return idMap.TryGetValue(id, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => list.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsAnyEnd()
        {
            return list.Any(item => item.IsEnd());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsAllEnd()
        {
            return list.All(item => item.IsEnd());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(T item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);

            idMap.Add(item.Id, item);
            personKeyMap.Add(item.UserKey, item);
            list.Add(item);
            if (PropertyName != null)
            {
                item.Container = this;
                if (PropertyName != nameof(ActivityInstance.Assigners))
                {
                    ActivityInstance.WorkItems.Add(item);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userKey"></param>
        /// <returns></returns>
        public bool Contains(DataKey userKey)
        {
            return personKeyMap.ContainsKey(userKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((T)item);
        }

        /// <summary>
        /// 移除指定人员的工作项
        /// </summary>
        /// <param name="personKey"></param>
        /// <returns></returns>
        public bool Remove(DataKey personKey)
        {
            T workItem;
            if (personKeyMap.TryGetValue(personKey, out workItem))
            {
                personKeyMap.Remove(personKey);
                list.Remove(workItem);
                removed.Add(workItem);
                if (PropertyName != null && PropertyName != nameof(ActivityInstance.Assigners))
                {
                    ActivityInstance.WorkItems.Remove(personKey);
                }
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<T> GetAllRemoved()
        {
            return removed.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="current"></param>
        /// <returns></returns>
        public override ActivityWorkItem GetNext(ActivityWorkItem current)
        {
            T currentItem = (T)current;

            int index = list.IndexOf(currentItem);
            if (index < 0)
            {
                return null;
            }

            int next = index + 1;
            if (next < Count)
            {
                return list[next];
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        internal override int IndexOf(ActivityWorkItem item)
        {
            return list.IndexOf((T)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public List<Edata> RemoveExisted(List<Edata> users)
        {
            users.RemoveAll(data => Contains(data.DataKey));
            return users;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractActivityWorkItemCollection
    {
        /// <summary>
        /// 
        /// </summary>
        public ActivityInstance ActivityInstance
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="current"></param>
        /// <returns></returns>
        public abstract ActivityWorkItem GetNext(ActivityWorkItem current);

        /// <summary>
        /// 获取索引数（用于排序）
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        internal abstract int IndexOf(ActivityWorkItem item);
    }
}
