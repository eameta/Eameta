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
using Ea.Data;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Acting
{
    /// <summary>
    /// 动作集合
    /// </summary>
    [XmlEnumerable(typeof(Action), true)]
    public sealed class ActionCollection : IEnumerable<Action>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly ActionSet owner;
        private readonly Dictionary<Comb, Action> dictionary = new();
        private readonly List<Action> list = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal ActionCollection(ActionSet owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="action"></param>
        void IXmlEnumerable.Add(object action)
        {
            Add((Action)action);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="action"></param>
        public void Add(Action action)
        {
            ArgumentValidation.CheckNull(nameof(action), action);
            ArgumentValidation.CheckEmpty(nameof(action.Id), action.Id);

            action.Parent = owner;
            dictionary.Add(action.Id, action);
            list.Add(action);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public bool Remove(Comb id)
        {
            Action action;
            if (dictionary.TryGetValue(id, out action))
            {
                list.Remove(action);
                return dictionary.Remove(id);
            }
            return false;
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
        public Action Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Action NullSafeGet(Comb id)
        {
            Action action;
            return dictionary.TryGetValue(id, out action) ? action : null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out Action action)
        {
            return dictionary.TryGetValue(id, out action);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="action"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool TryGet<T>(Comb id, out T action) where T: Action
        {
            Action obj;
            if( dictionary.TryGetValue(id, out obj))
            {
                action = (T)obj;
                return true;
            }
            action = default(T);
            return false;
        }

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            foreach(Action action in this)
            {
                action.InternalInitialize(runningContext);
            }
        }

        #endregion

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<Action> IEnumerable<Action>.GetEnumerator()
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

        #endregion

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
            if (!CUtil.Move(list, start, count, target))
            {
                return false;
            }
            return true;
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
