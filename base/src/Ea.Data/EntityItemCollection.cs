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
using System.Collections;
using System.Collections.Generic;
using Ea.Data.Properties;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class EntityItemCollection<T> : IEnumerable<T>, IXmlEnumerable where T : EntityItem
    {
        private readonly Entity owner;
        private readonly bool isAllItem;
        private readonly List<T> list = new List<T>();
        private readonly Dictionary<string, T> dictionary = new Dictionary<string, T>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="isAllItem"></param>
        protected EntityItemCollection(Entity owner, bool isAllItem)
        {
#if DEBUG
            Debug.AssertIsNotNull(owner);
#endif
            this.owner = owner;
            this.isAllItem = isAllItem;
        }

        /// <summary>
        /// 
        /// </summary>
        public Entity Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public T this[int index]
        {
            get
            {
                ArgumentValidation.CheckRange(nameof(index), index, 0, list.Count - 1);
                return list[index];
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public T this[string name]
        {
            get
            {
                ArgumentValidation.CheckNull(nameof(name), name);
                try
                {
                    return dictionary[name];
                }
                catch (KeyNotFoundException ex)
                {
                    throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_EntityItemCollection_KeyNotFound, owner.Name, GetType().Name, name), ex);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((T) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(T item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);

            try
            {
                item.Validate();
            }
            catch (Exception ex)
            {
                throw new EntityException(Formatter.String(Resources.Ex_Ea_Data_EntityItemCollection_AddFailed, owner.Name, GetType().Name, item.GetType().Name), ex);
            }

            try
            {
                OnBeforeAdding(item);

                dictionary.Add(item.Name, item);

                if (!isAllItem)
                {
                    item.Parent = owner;
                    owner.Items.Add(item);
                }
            }
            catch (ArgumentException ex)
            {
                throw new EntityException(Formatter.String(Resources.Ex_Ea_Data_EntityItemCollection_KeyExisted, owner.Name, GetType().Name, item.GetType().Name, item.Name), ex);
            }
            list.Add(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected virtual void OnBeforeAdding(T item)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(string name, out T item)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return dictionary.TryGetValue(name, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Contains(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return dictionary.ContainsKey(name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryFindByField(string fieldName, out T item)
        {
            foreach(T tryItem in this)
            {
                if (tryItem.IsIncludeField(fieldName))
                {
                    item = tryItem;
                    return true;
                }
            }

            item = default(T);
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public void Remove(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);

            T item;
            if (!dictionary.TryGetValue(name, out item))
            {
                return;
            }

            dictionary.Remove(name);
            list.Remove(item);
            if (!isAllItem)
            {
                owner.Items.Remove(item.Name);
            }
            OnRemoved(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected virtual void OnRemoved(T item)
        {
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
        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}