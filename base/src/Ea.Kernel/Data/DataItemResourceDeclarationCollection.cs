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
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(DataItemResourceDeclaration))]
    public sealed class DataItemResourceDeclarationCollection: IEnumerable<DataItemResourceDeclaration>, IXmlEnumerable, IReorderable, ISecondaryMetaModelEnumerable
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly List<DataItemResourceDeclaration> list = new List<DataItemResourceDeclaration>();
        private readonly Dictionary<string, DataItemResourceDeclaration> dictionary = new Dictionary<string, DataItemResourceDeclaration>();
        private readonly Dictionary<string, DataItemResourceDeclaration> aliasMap = new();

        private readonly Dictionary<string, DataItemResource> globalNameItems = new();
        private readonly Dictionary<string, DataItemResource> aliasItems = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="isMulti"></param>
        internal DataItemResourceDeclarationCollection(DataResourceDeclaration owner, bool isMulti)
        {
            Owner = owner;
            IsMulti = isMulti;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataResourceDeclaration Owner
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
        public void Add(DataItemResourceDeclaration item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);

            // 检查别名重复
            if (item.EnableAlias)
            {
                if (Owner.Items.ContainsAlias(item.Alias) || Owner.MultiItems.ContainsAlias(item.Alias))
                {
                    throw new ArgumentException($"Alias \"{item.Alias}\" has existed.");
                }
                aliasMap.Add(item.Alias, item);
            }

            item.IsMulti = IsMulti;
            dictionary.Add(item.ContainerKey, item);
            list.Add(item);
            item.SetParentMetaModel(Owner);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            try
            {
                Add((DataItemResourceDeclaration)item);
            }
            catch(Exception ex)
            {
                // 忽略xml反序列化错误
                Logger.Error($"插入DataItemResourceDeclaration失败！", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="containerKey"></param>
        /// <returns></returns>
        public bool Delete(string containerKey)
        {
            ArgumentValidation.CheckNull(nameof(containerKey), containerKey);
            DataItemResourceDeclaration dird;
            if (dictionary.TryGetValue(containerKey, out dird))
            {
                dictionary.Remove(containerKey);
                list.Remove(dird);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public bool Contains(Type type, string itemKey)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return dictionary.ContainsKey(DataItemResource.BuildContainerKey(type, itemKey));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="containerKey"></param>
        /// <returns></returns>
        public bool Contains(string containerKey)
        {
            ArgumentValidation.CheckEmpty(nameof(containerKey), containerKey);
            return dictionary.ContainsKey(containerKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="alias"></param>
        /// <returns></returns>
        public bool ContainsAlias(string alias)
        {
            ArgumentValidation.CheckNull(nameof(alias), alias);
            return aliasMap.ContainsKey(alias);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="containerKey"></param>
        /// <returns></returns>
        public DataItemResourceDeclaration Get(string containerKey)
        {
            ArgumentValidation.CheckEmpty(nameof(containerKey), containerKey);
            return dictionary[containerKey];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public DataItemResourceDeclaration Get(Type type, string itemKey)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return dictionary[DataItemResource.BuildContainerKey(type, itemKey)];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="dird"></param>
        /// <returns></returns>
        public bool TryGet(Type type, string itemKey, out DataItemResourceDeclaration dird)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return dictionary.TryGetValue(DataItemResource.BuildContainerKey(type, itemKey), out dird);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dird"></param>
        /// <param name="position"></param>
        public void MoveTo(DataItemResourceDeclaration dird, int position)
        {
            if (list.Remove(dird))
            {
                list.Insert(position, dird);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => dictionary.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            foreach(DataItemResourceDeclaration dird in this)
            {
                DataItemResource dir = dird.CreateDataItemResource(runningContext, Owner.OwnerId);
                globalNameItems.Add(dir.GlobalName, dir);
                if (dir.HasAlias && !aliasItems.ContainsKey(dir.Alias))
                {
                    aliasItems.Add(dir.Alias, dir);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<DataItemResourceDeclaration> GetEnumerator()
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return dictionary[index];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        public void Remove(string index)
        {
            Delete(index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetDataItemResource(string globalName, out DataItemResource value)
        {
            return aliasItems.TryGetValue(globalName, out value) || globalNameItems.TryGetValue(globalName, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<DataItemResource> GetDataItemResourceEnumerator()
        {
            return globalNameItems.Values.GetEnumerator();
        }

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
            return CUtil.Move<DataItemResourceDeclaration>(list, start, count, target);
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
