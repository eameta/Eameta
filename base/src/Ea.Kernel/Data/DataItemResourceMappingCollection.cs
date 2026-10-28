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

using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(DataItemResourceMapping))]
    public sealed class DataItemResourceMappingCollection : IEnumerable<DataItemResourceMapping>, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly Dictionary<Comb, DataItemResourceMapping> idMap = new Dictionary<Comb, DataItemResourceMapping>();
        private readonly Dictionary<string, DataItemResourceMapping> mappedContainerKeyDictionary = new Dictionary<string, DataItemResourceMapping>();
        private readonly Dictionary<string, DataItemResourceMapping> mappedGlobalNameDictionary = new Dictionary<string, DataItemResourceMapping>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="isMulti"></param>
        internal DataItemResourceMappingCollection(DataResourceMapping owner, bool isMulti)
        {
            Owner = owner;
            IsMulti = isMulti;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataResourceMapping Owner
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsMulti
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(DataItemResourceMapping item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            ArgumentValidation.CheckEmpty(nameof(item.Id), item.Id);
            try
            {
                idMap.Add(item.Id, item);
                mappedContainerKeyDictionary.Add(item.MappedContainerKey, item);
                mappedGlobalNameDictionary.Add(item.MappedGlobalName, item);
                item.SetParentMetaModel(Owner);
                item.IsMulti = IsMulti;
            }
            catch
            {
                idMap.Remove(item.Id);
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((DataItemResourceMapping)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Delete(Comb id)
        {
            DataItemResourceMapping dirm;
            if (idMap.TryGetValue(id, out dirm))
            {
                idMap.Remove(id);
                mappedContainerKeyDictionary.Remove(dirm.MappedContainerKey);
                return true;
            }
            return false;
        }

        #region MappedContainerKey 相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="mappedItemKey"></param>
        /// <returns></returns>
        public DataItemResourceMapping GetByMappedItemKey(Type type, string mappedItemKey)
        {
            string mappedContainerKey = DataItemResource.BuildContainerKey(type, mappedItemKey);
            return mappedContainerKeyDictionary[mappedContainerKey];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mappedContainerKey"></param>
        /// <returns></returns>
        public DataItemResourceMapping GetByMappedContainerKey(string mappedContainerKey)
        {
            return mappedContainerKeyDictionary[mappedContainerKey];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mappedContainerKey"></param>
        /// <param name="dirm"></param>
        /// <returns></returns>
        public bool TryGetByMappedContainerKey(string mappedContainerKey, out DataItemResourceMapping dirm)
        {
            return mappedContainerKeyDictionary.TryGetValue(mappedContainerKey, out dirm);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="mappedItemKey">项名</param>
        /// <param name="dirm"></param>
        /// <returns></returns>
        public bool TryGetByMappedItemKey(Type type, string mappedItemKey, out DataItemResourceMapping dirm)
        {
            string mappedContainerKey = DataItemResource.BuildContainerKey(type, mappedItemKey);
            return mappedContainerKeyDictionary.TryGetValue(mappedContainerKey, out dirm);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="mappedItemKey"></param>
        /// <returns></returns>
        public bool ContainsMappedItemKey(Type type, string mappedItemKey)
        {
            string mappedContainerKey = DataItemResource.BuildContainerKey(type, mappedItemKey);
            return mappedContainerKeyDictionary.ContainsKey(mappedContainerKey);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mappedGlobalName">项名</param>
        /// <param name="dirm"></param>
        /// <returns></returns>
        public bool TryGetByMappedGlobalName(string mappedGlobalName, out DataItemResourceMapping dirm)
        {
            ArgumentValidation.CheckNull(nameof(mappedGlobalName), mappedGlobalName);
            return mappedGlobalNameDictionary.TryGetValue(mappedGlobalName, out dirm);
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            idMap.Clear();
            mappedContainerKeyDictionary.Clear();
            mappedGlobalNameDictionary.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => idMap.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<DataItemResourceMapping> GetEnumerator()
        {
            return idMap.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return idMap.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public ISecondaryMetaModel Get(string index)
        {
            return idMap[Plain.DeserializeComb(index)];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        public void Remove(string index)
        {
            Delete(Plain.DeserializeComb(index));
        }
    }
}
