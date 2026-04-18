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
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [DataItemResource]
    [TypeAbbreviation(nameof(EdataTable))]
    public sealed class EdataTable: ICollection<Edata>
    {
        private readonly Entity entity;
        private readonly List<Edata> list = new List<Edata>();
        private readonly Dictionary<Comb, Edata> dictionary = new Dictionary<Comb, Edata>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        public EdataTable(Entity entity): this(entity, 0)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="capacity"></param>
        public EdataTable(Entity entity, int capacity)
        {
            this.entity = entity;
            if (capacity > 0)
            {
                list = new List<Edata>(capacity);
                dictionary = new Dictionary<Comb, Edata>(capacity);
            }
            else
            {
                list = new List<Edata>();
                dictionary = new Dictionary<Comb, Edata>();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public Entity Entity
        {
            get { return entity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get { return entity.Name; }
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
        public bool IsReadOnly
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Edata this[int index]
        {
            get { return list[index]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public void Add( Edata data )
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            if (data.Entity.HasIdField)
            {
                dictionary.Add(data.Id, data);
            }
            list.Add(data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        public void AddRange(IEnumerable<Edata> enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            foreach(Edata data in enumerable)
            {
                if (data.Entity.HasIdField && !dictionary.ContainsKey(data.Id))
                {
                    dictionary.Add(data.Id, data);
                }
            }
            list.AddRange(enumerable);
        }

        /// <summary>
        /// 新增或替换数据，替换时，保持原来位置不变
        /// </summary>
        /// <param name="data"></param>
        public void Set(Edata data)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            if (data.Entity.HasIdField)
            {
                Edata existed;
                int index = -1;
                if (dictionary.TryGetValue(data.Id, out existed))
                {
                    dictionary.Remove(data.Id);
                    index = list.IndexOf(existed);
                    list.Remove(existed);
                }
                dictionary.Add(data.Id, data);
                if (index > 0)
                {
                    list.Insert(index, data);
                }
                else
                {
                    list.Add(data);
                }
            }
            else
            {
                list.Add(data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        public void RemoveAt(int index)
        {
            if (index >= 0 && index < list.Count)
            {
                Edata data = list[index];
                if (data.Entity.HasIdField)
                {
                    dictionary.Remove(data.Id);
                    list.RemoveAt(index);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public void Remove(Comb id)
        {
            Edata data;
            if (dictionary.TryGetValue(id, out data))
            {
                list.Remove(data);
                dictionary.Remove(id);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Remove(Edata item)
        {
            if (list.Remove(item))
            {
                if (item.Entity.HasIdField)
                {
                    dictionary.Remove(item.Id);
                }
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
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Contains(Comb id)
        {
            return dictionary.ContainsKey(id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Contains(Edata item)
        {
            return list.Contains(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="array"></param>
        /// <param name="arrayIndex"></param>
        public void CopyTo(Edata[] array, int arrayIndex)
        {
            list.CopyTo(array, arrayIndex);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<Edata> IEnumerable<Edata>.GetEnumerator()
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

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<Edata> ToList()
        {
            return new List<Edata>();
        }
    }
}
