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
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 数据岛事务，存放未提交数据，可以嵌套多层
    /// </summary>
    [DebuggerDisplayAttribute("cache ({this." + nameof(cache) + ".Count} items)")]
    public sealed class DataIslandTransaction: IDataIslandTransaction
    {
        private readonly IDataIsland parent;
        private readonly Dictionary<DataKey, DataIslandData> cache;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataIsland"></param>
        internal DataIslandTransaction(IDataIsland dataIsland)
        {
            ArgumentValidation.CheckNull(nameof(dataIsland), dataIsland);
            parent = dataIsland;
            cache = new Dictionary<DataKey, DataIslandData>();
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id => parent.Id;

        /// <summary>
        /// 创建人
        /// </summary>
        public DataKey Creator => parent.Creator;

        /// <summary>
        /// 
        /// </summary>
        public IDataIsland Parent => parent;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public bool ContainsInTransaction(DataKey dataKey)
        {
            return cache.ContainsKey(dataKey);
        }

        /// <summary>
        /// 创建数据，加入新建集合
        /// </summary>
        /// <param name="dataKey"></param>
        public void Create(DataKey dataKey)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);

            DataIslandData dataIslandData = new DataIslandData(dataKey);
            dataIslandData.SelfDataStatus = DataStatus.New;
            cache.Add(dataKey, dataIslandData);
        }

        /// <summary>
        /// 创建数据，加入新建集合
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemNameValues"></param>
        public void Set(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> itemNameValues)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);

            DataIslandData parentData;
            if (TryGetImpl(parent, dataKey, out parentData))
            {
                foreach(KeyValuePair<string, object> itemNameValue in itemNameValues)
                {
                    if (parentData.Compare(itemNameValue.Key, itemNameValue.Value))
                    {
                        // 删除重复设置值
                        RemoveItemValueImpl(dataKey, itemNameValue.Key);
                    }
                    else
                    {
                        AddOrModifyItemValueImpl(dataKey, itemNameValue.Key, itemNameValue.Value, false);
                    }
                }
            }
            else
            {
                foreach (KeyValuePair<string, object> itemNameValue in itemNameValues)
                {
                    AddOrModifyItemValueImpl(dataKey, itemNameValue.Key, itemNameValue.Value, false);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemName"></param>
        /// <param name="itemValue"></param>
        public void Set(DataKey dataKey, string itemName, object itemValue)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);
            ArgumentValidation.CheckEmpty(nameof(itemName), itemName);

            // 与本次事务已有数据相比
            DataIslandData currentExisted;
            if (cache.TryGetValue(dataKey, out currentExisted))
            {
                currentExisted[itemName] = itemValue;
            }

            DataIslandData parentData;
            if (TryGetImpl(parent, dataKey, out parentData))
            {
                if (currentExisted.DataStatus == parentData.DataStatus && parentData.Compare(itemName, itemValue))
                {
                    // 删除重复设置值
                    RemoveItemValueImpl(dataKey, itemName);
                }
                else
                {
                    AddOrModifyItemValueImpl(dataKey, itemName, itemValue, false);
                }
            }
            else
            {
                AddOrModifyItemValueImpl(dataKey, itemName, itemValue, false);
            }
        }

        /// <summary>
        /// 删除键值对
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemName"></param>
        private void RemoveItemValueImpl(DataKey dataKey, string itemName)
        {
            DataIslandData data;
            if (!cache.TryGetValue(dataKey, out data))
            {
                return;
            }

            data.RemoveItem(itemName);
            if (data.Count == 0)
            {
                cache.Remove(dataKey);
            }
        }

        /// <summary>
        /// 新增或修改键值对
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemName"></param>
        /// <param name="itemValue"></param>
        /// <param name="isNew"></param>
        private void AddOrModifyItemValueImpl(DataKey dataKey, string itemName, object itemValue, bool isNew)
        {
            DataIslandData data;
            if (!cache.TryGetValue(dataKey, out data))
            {
                DataIslandData parentData;
                if (TryGetImpl(parent, dataKey, out parentData))
                {
                    data = new DataIslandData(parentData);
                }
                else
                {
                    data = new DataIslandData(dataKey);
                    if (isNew)
                    {
                        data.SelfDataStatus = DataStatus.New;
                    }
                }
                cache.Add(dataKey, data);
            }
            data[itemName] = itemValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        public void Delete(DataKey dataKey)
        {
            DataIslandData data;
            if (!cache.TryGetValue(dataKey, out data))
            {
                DataIslandData parentData;
                if (TryGetImpl(parent, dataKey, out parentData))
                {
                    if (parentData.DataStatus == DataStatus.Deleting)
                    {
                        // 已是删除状态，不需要设置
                        return;
                    }

                    data = new DataIslandData(parentData);
                }
                else
                {
                    data = new DataIslandData(dataKey);
                }
                cache.Add(dataKey, data);
            }
            data.SelfDataStatus = DataStatus.Deleting;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemNameValues"></param>
        public void Delete(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> itemNameValues)
        {
            DataIslandData data;
            if (!cache.TryGetValue(dataKey, out data))
            {
                DataIslandData parentData;
                if (TryGetImpl(parent, dataKey, out parentData))
                {
                    if (parentData.DataStatus == DataStatus.Deleting)
                    {
                        // 已是删除状态，不需要设置
                        return;
                    }

                    data = new DataIslandData(parentData);
                }
                else
                {
                    data = new DataIslandData(dataKey);
                }
                cache.Add(dataKey, data);

                data.SelfDataStatus = DataStatus.Deleting;
                foreach (KeyValuePair<string, object> itemNameValue in itemNameValues)
                {
                    Set(dataKey, itemNameValue.Key, itemNameValue.Value);
                }
            }
            else
            {
                data.SelfDataStatus = DataStatus.Deleting;
            }
        }


        /// <summary>
        /// 从数据岛中清除指定标识数据（注意：清除不是删除，仅仅是从数据岛中去掉而已）
        /// </summary>
        /// <param name="dataKey"></param>
        public void Remove(DataKey dataKey)
        {
            cache.Remove(dataKey);
            parent.Remove(dataKey);
        }

        /// <summary>
        /// 设置指定数据为已保存
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="value"></param>
        public void SetSaved(DataKey dataKey, bool value)
        {
            DataIslandData dataIslandData;
            if (cache.TryGetValue(dataKey, out dataIslandData))
            {
                dataIslandData.Saved = value;
                return;
            }
            parent.SetSaved(dataKey, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private bool TryGetImpl(DataKey dataKey, out DataIslandData data)
        {
            if (cache.TryGetValue(dataKey, out data))
            {
                return true;
            }

            return TryGetImpl(parent, dataKey, out data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataIsland"></param>
        /// <param name="dataKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private static bool TryGetImpl(IDataIsland dataIsland, DataKey dataKey, out DataIslandData data)
        {
            DataIslandTransaction transaction = dataIsland as DataIslandTransaction;
            if (transaction != null)
            {
                return transaction.TryGetImpl(dataKey, out data);
            }
            else
            {
                return ((DataIsland)dataIsland).TryGetImpl(dataKey, out data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public DataIslandData Get(DataKey dataKey)
        {
            DataIslandData data;
            if (cache.TryGetValue(dataKey, out data))
            {
                return data.AsReadOnly();
            }
            return parent.Get(dataKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryGet(DataKey dataKey, out DataIslandData data)
        {
            DataIslandData did;
            if (cache.TryGetValue(dataKey, out did))
            {
                data = did.AsReadOnly();
                return true;
            }
            return parent.TryGet(dataKey, out data);
        }

        /// <summary>
        /// 将事务上数据合并到根数据岛上
        /// </summary>
        public void MergeToRoot()
        {
            // 找到根数据岛
            IDataIsland root = this;
            while(root is IDataIslandTransaction)
            {
                root = ((IDataIslandTransaction)root).Parent;
            }

            if (root == null)
            {
                throw new CodeException("DataIsland cannot be null.");
            }

            MergeToRootImpl((DataIsland)root);
        }

        /// <summary>
        /// 从第一层事务开始将多层事务中的数据合并到根数据岛
        /// </summary>
        /// <param name="root"></param>
        private void MergeToRootImpl(DataIsland root)
        {
            if (Parent != root)
            {
                ((DataIslandTransaction)Parent).MergeToRootImpl(root);
            }

            foreach(DataIslandData dataIslandData in cache.Values)
            {
                root.Merge(dataIslandData);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public void Merge(DataIslandData data)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        internal void InsertInternal(DataIslandData data)
        {
            cache.Add(data.DataKey, data);
        }

        /// <summary>
        /// 本层是否为空
        /// </summary>
        public bool IsSelfEmpty
        {
            get { return cache.Count == 0; }
        }

        /// <summary>
        /// 是否为空
        /// </summary>
        public bool IsEmpty
        {
            get
            {
                if ( cache.Count > 0)
                {
                    return false;
                }
                return Parent.IsEmpty;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isRecursive"></param>
        /// <returns></returns>
        public ICollection<DataIslandData> GetAllChanged(bool isRecursive)
        {
            Dictionary<DataKey, DataIslandData> results = new Dictionary<DataKey, DataIslandData>();
            if (isRecursive)
            {
                GetAllChangedImplRecursive(results, this);
            }
            else
            {
                GetAllChangedImpl(results, this);
            }

            return results.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="results"></param>
        /// <param name="transaction"></param>
        private void GetAllChangedImplRecursive(Dictionary<DataKey, DataIslandData> results, IDataIslandTransaction transaction)
        {
            if (transaction.Parent is IDataIslandTransaction)
            {
                GetAllChangedImplRecursive(results, (IDataIslandTransaction)transaction.Parent);
            }
            GetAllChangedImpl(results, transaction);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="results"></param>
        /// <param name="transaction"></param>
        private void GetAllChangedImpl(Dictionary<DataKey, DataIslandData> results, IDataIslandTransaction transaction)
        {
            foreach (DataIslandData dataIslandData in ((DataIslandTransaction)transaction).cache.Values)
            {
                DataIslandData result;
                if (!results.TryGetValue(dataIslandData.DataKey, out result))
                {
                    result = new DataIslandData(dataIslandData.DataKey);
                    results.Add(result.DataKey, result);
                }
                if (dataIslandData.IsDataStatusSetted)
                {
                    result.SelfDataStatus = dataIslandData.SelfDataStatus;
                }

                IEnumerator<KeyValuePair<string, object>> enumerator = dataIslandData.GetItems();
                while (enumerator.MoveNext())
                {
                    result[enumerator.Current.Key] = enumerator.Current.Value;
                }
            }
        }

        #region 遍历数据

        /// <summary>
        /// 遍历数据
        /// </summary>
        /// <param name="sn"></param>
        /// <param name="action"></param>
        public void Recurse(int sn, Action<DataIslandData> action)
        {
            foreach(DataIslandData cacheData in cache.Values)
            {
                if (cacheData.Sn == sn)
                {
                    action(cacheData.AsReadOnly());
                }
            }
            parent.Recurse(sn, delegate(DataIslandData data) { 
                if (cache.ContainsKey(data.DataKey))
                {
                    return;
                }
                action(data);
            });
        }

        /// <summary>
        /// 遍历数据
        /// </summary>
        /// <param name="action"></param>
        /// <returns></returns>
        public void Recurse(Action<DataIslandData> action)
        {
            foreach (DataIslandData cacheData in cache.Values)
            {
                action(cacheData.AsReadOnly());
            }
            parent.Recurse(delegate (DataIslandData data) {
                if (cache.ContainsKey(data.DataKey))
                {
                    return;
                }
                action(data);
            });
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        private string DebuggerInfo
        {
            get => Inspect();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            StringBuilder builder = new StringBuilder();
            InspectImpl(builder, 0);
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="indent"></param>
        internal void InspectImpl(StringBuilder builder, int indent)
        {
            string suffix = new String(' ', Math.Max(0, indent));

            builder.Append(suffix).AppendFormat("Cache ({0} items)", cache.Count).AppendLine();
            foreach (KeyValuePair<DataKey, DataIslandData> keyValuePair in cache)
            {
                keyValuePair.Value.InspectImpl(builder, indent + 4);
            }

            builder.Append(suffix).AppendFormat("Parent ({0})", parent.GetType().Name).AppendLine();
            DataIslandTransaction parentTransaction = parent as DataIslandTransaction;
            if (parentTransaction != null)
            {
                parentTransaction.InspectImpl(builder, indent + 4);
            }
            else
            {
                ((DataIsland)parent).InspectImpl(builder, indent + 4);
            }
        }

    }
}
