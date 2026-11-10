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
using Ea.Meta;
using Ea.Xml;
using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Workflowing
{
    /// <summary>
    /// 连接弧集合，包括所有从当前活动发出的所有连接弧
    /// </summary>
    [XmlEnumerable(typeof(Transition), true)]
    public sealed class TransitionCollection : IXmlEnumerable, IEnumerable<Transition>, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly Activity activity;
        private readonly Dictionary<Comb, Transition> dictionary = new Dictionary<Comb, Transition>();
        private readonly List<Transition> list = new List<Transition>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="activity"></param>
        internal TransitionCollection(Activity activity)
        {
            this.activity = activity;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Transition Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="transition"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out Transition transition)
        {
            return dictionary.TryGetValue(id, out transition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((Transition) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transition"></param>
        public void Add(Transition transition)
        {
            ArgumentValidation.CheckNull(nameof(transition), transition);
            ArgumentValidation.CheckEmpty($"{nameof(transition)}.{nameof(Transition.Id)}", transition.Id);
            InnerAdd(transition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transitions"></param>
        public void AddRange(IEnumerable<Transition> transitions)
        {
            ArgumentValidation.CheckNull(nameof(transitions), transitions);
            foreach (var transition in transitions)
            {
                InnerAdd(transition);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transition"></param>
        private void InnerAdd(Transition transition)
        {
            transition.Parent = activity;
            dictionary.Add(transition.Id, transition);
            list.Add(transition);
            activity.ClearTransitionCache();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            Transition transition;
            if (dictionary.TryGetValue(id, out transition))
            {
                transition.Parent = null;
                dictionary.Remove(id);
                list.Remove(transition);
                activity.ClearTransitionCache();
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            dictionary.Clear();
            list.Clear();
        }

        /// <summary>
        /// 切换目标连接弧的类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="id"></param>
        /// <returns>转换后的连接弧</returns>
        public T ChangeType<T>(Comb id) where T : Transition, new()
        {
            if (!TryGet(id, out Transition transition))
            {
                return default(T);
            }

            T _new = new T();
            _new.Id = id;
            _new.ToActivityId = transition.ToActivityId;

            int index = list.IndexOf(transition);
            list.Remove(transition);
            list.Insert(index, _new);
            dictionary.Remove(id);
            dictionary.Add(id, _new);
            transition.Parent = null;
            _new.Parent = activity;
            activity.ClearTransitionCache();
            return _new;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transition"></param>
        /// <returns></returns>
        public int IndexOf(Transition transition)
        {
            return list.IndexOf(transition);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.Collections.Generic.IEnumerator`1"/> that can be used to iterate through the collection.
        /// </returns>
        /// <filterpriority>1</filterpriority>
        public IEnumerator<Transition> GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// Returns an enumerator that iterates through a collection.
        /// </summary>
        /// <returns>
        /// An <see cref="T:System.Collections.IEnumerator"/> object that can be used to iterate through the collection.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #region ISecondaryMetaModelEnumerable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Get(Plain.DeserializeComb(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            Remove(Plain.DeserializeComb(index));
        }

        #endregion

        #region IReorderable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        bool IReorderable.Move(int start, int count, int target)
        {
            return CUtil.Move(list, start, count, target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="originalPositions"></param>
        void IReorderable.Reorder(int[] originalPositions)
        {
            CUtil.Reorder(list, originalPositions);
        }

        #endregion
    }
}
