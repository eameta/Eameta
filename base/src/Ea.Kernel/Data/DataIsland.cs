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

using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 存放处理过程中的数据的小型数据库，可用于UI、命令、流程等存放正在处理并尚未保持的数据。
    /// 分布式系统中，数据岛应拆分存放到如Redis的缓存服务中
    /// </summary>
    [DebuggerDisplayAttribute("{GetType().Name} {" + nameof(Id) + "} ({this." + nameof(dictionaries) + ".Count} dictionaries)")]
    [ProtoContract]
    public sealed class DataIsland : IDataIsland
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        // 如果不涉及多步执行的情况，数据岛并不需要持久化保存。
        // 需要持久化保存的数据岛，应在创建时声明。

        [ProtoMember(2)]
        private readonly Dictionary<int, DataIslandDataDictionary> dictionaries = new Dictionary<int, DataIslandDataDictionary>();

        /// <summary>
        /// 
        /// </summary>
        private DataIsland()
        {
        }

        /// <summary>
        /// 存放处理过程中的变更数据，可用于UI、命令、流程等存放正在处理并尚未保持的数据。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="creator"></param>
        internal DataIsland(Comb id, DataKey creator)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            Id = id;
            Creator = creator;
        }

        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(1)]
        public Comb Id
        {
            get;
            private set;
        }

        /// <summary>
        /// 创建人
        /// </summary>
        [ProtoMember(3)]
        public DataKey Creator
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsEmpty
        {
            get
            {
                if( dictionaries.Count == 0)
                {
                    return true;
                }

                foreach(KeyValuePair<int, DataIslandDataDictionary> keyValuePair in dictionaries)
                {
                    if (keyValuePair.Value.Values.Count > 0)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        /// <summary>
        /// 单数据查询
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public DataIslandData Get(DataKey dataKey)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);

            DataIslandDataDictionary dictionary;
            if (dictionaries.TryGetValue(dataKey.EntitySn, out dictionary))
            {
                DataIslandData data;
                if (dictionary.TryGet(dataKey.Id, out data))
                {
                    return data.AsReadOnly();
                }
            }

            throw new NotFoundException(string.Format("Cannot find data by {0}.", dataKey));
        }

        /// <summary>
        /// 单数据查询
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryGet(DataKey dataKey, out DataIslandData data)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);

            DataIslandData did;
            if(TryGetImpl(dataKey, out did))
            {
                data = did.AsReadOnly();
                return true;
            }

            data = null;
            return false;
        }

        /// <summary>
        /// 单数据查询实现
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool TryGetImpl(DataKey dataKey, out DataIslandData data)
        {
            DataIslandDataDictionary dictionary;
            if (dictionaries.TryGetValue(dataKey.EntitySn, out dictionary))
            {
                return dictionary.TryGet(dataKey.Id, out data);
            }

            data = null;
            return false;
        }

        /// <summary>
        /// 新建指定数据
        /// </summary>
        /// <param name="dataKey"></param>
        public void Create(DataKey dataKey)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);

            DataIslandDataDictionary dict;
            if (!dictionaries.TryGetValue(dataKey.EntitySn, out dict))
            {
                dictionaries.Add(dataKey.EntitySn, dict = new DataIslandDataDictionary(dataKey.EntitySn));
            }
            dict.Create(dataKey.Id).SelfDataStatus = DataStatus.New;
        }

        /// <summary>
        /// 创建数据，加入新建集合
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemNameValues"></param>
        public void Set(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> itemNameValues)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);

            foreach (KeyValuePair<string, object> itemNameValue in itemNameValues)
            {
                Set(dataKey, itemNameValue.Key, itemNameValue.Value);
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
            DataIslandDataDictionary dict;
            if (!dictionaries.TryGetValue(dataKey.EntitySn, out dict))
            {
                dictionaries.Add(dataKey.EntitySn, dict = new DataIslandDataDictionary(dataKey.EntitySn));
            }
            dict.Set(dataKey.Id, itemName, itemValue);
            if (Logger.IsDebugEnabled)
            {
                Logger.Debug($"数据岛设值 {dataKey} : {itemName} = {itemName}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        private DataIslandData GetOrCreateImpl(DataKey dataKey)
        {
            DataIslandDataDictionary dict;
            if (!dictionaries.TryGetValue(dataKey.EntitySn, out dict))
            {
                dictionaries.Add(dataKey.EntitySn, dict = new DataIslandDataDictionary(dataKey.EntitySn));
            }
            return dict.EnsureGet(dataKey.Id);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="dataKey"></param>
        public void Delete(DataKey dataKey)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);

            DataIslandData data = GetOrCreateImpl(dataKey);

            if(data.DataStatus == DataStatus.New)
            {
                // 新增的数据，不能在这里删除，应该是在数据岛事务中删除
                throw new DataIslandException(string.Format("Cannot delete new data {0}. Please use transaction.", dataKey));
            }

            data.SelfDataStatus = DataStatus.Deleting;
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemNameValues"></param>
        public void Delete(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> itemNameValues)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);

            DataIslandData data = GetOrCreateImpl(dataKey);

            if (data.DataStatus == DataStatus.New)
            {
                // 新增的数据，不能在这里删除，应该是在数据岛事务中删除
                throw new DataIslandException(string.Format("Cannot delete new data {0}. Please use transaction.", dataKey));
            }

            foreach (KeyValuePair<string, object> itemNameValue in itemNameValues)
            {
                Set(dataKey, itemNameValue.Key, itemNameValue.Value);
            }

            data.SelfDataStatus = DataStatus.Deleting;
        }

        /// <summary>
        /// 从数据岛中清除指定标识数据（注意：清除不是删除，仅仅是从数据岛中去掉而已）
        /// </summary>
        /// <param name="dataKey"></param>
        public void Remove(DataKey dataKey)
        {
            DataIslandDataDictionary dict;
            if (dictionaries.TryGetValue(dataKey.EntitySn, out dict))
            {
                dict.Remove(dataKey.Id);
            }
        }

        /// <summary>
        /// 设置指定数据为已保存，找不到时忽略（比如被假修改的数据）
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="value"></param>
        public void SetSaved(DataKey dataKey, bool value)
        {
            DataIslandDataDictionary dict;
            if (dictionaries.TryGetValue(dataKey.EntitySn, out dict))
            {
                DataIslandData dataIslandData;
                if (dict.TryGet(dataKey.Id, out dataIslandData))
                {
                    dataIslandData.Saved = value;
                    return;
                }
            }
        }

        #region 遍历数据

        /// <summary>
        /// 遍历数据
        /// </summary>
        /// <param name="sn"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        public void Recurse(int sn, Action<DataIslandData> action)
        {
            DataIslandDataDictionary didd;
            if (dictionaries.TryGetValue(sn, out didd))
            {
                foreach (DataIslandData did in didd.Values)
                {
                    action(did.AsReadOnly());
                }
            }
        }

        /// <summary>
        /// 遍历数据
        /// </summary>
        /// <param name="action"></param>
        /// <returns></returns>
        public void Recurse(Action<DataIslandData> action)
        {
            foreach (DataIslandDataDictionary didd in dictionaries.Values)
            {
                foreach (DataIslandData did in didd.Values)
                {
                    action(did.AsReadOnly());
                }
            }
        }

        /// <summary>
        /// 遍历原生数据（即不对<see cref="DataIslandData">进行只读包装）
        /// </summary>
        /// <param name="action"></param>
        /// <returns></returns>
        internal void RecurseOriginal(Action<DataIslandData> action)
        {
            foreach (DataIslandDataDictionary didd in dictionaries.Values)
            {
                foreach (DataIslandData did in didd.Values)
                {
                    action(did);
                }
            }
        }

        #endregion

        #region 合并

        /// <summary>
        /// 合并
        /// </summary>
        /// <param name="data"></param>
        internal void Merge(DataIslandData data)
        {
            switch (data.SelfDataStatus)
            {
                case DataStatus.Deleting:
                    MergeDeleting(data.DataKey);
                    break;

                case DataStatus.Existing:
                    MergeExisting(data);
                    break;

                case DataStatus.New:
                    MergeNew(data);
                    break;
            }
        }

        /// <summary>
        /// 合并删除
        /// </summary>
        /// <param name="dataKey"></param>
        private void MergeDeleting(DataKey dataKey)
        {
            DataIslandData dataIslandData = GetOrCreateImpl(dataKey);
            if (dataIslandData.SelfDataStatus == DataStatus.New)
            {
                // 数据新增后再删除，合并结果为无动作，直接从数据岛中去掉即可
                dictionaries[dataKey.EntitySn].Remove(dataKey.Id);
                return;
            }
            dataIslandData.SelfDataStatus = DataStatus.Deleting;
        }

        /// <summary>
        /// 合并修改
        /// </summary>
        /// <param name="dataKey"></param>
        private void MergeExisting(DataIslandData dataIslandData)
        {
            DataKey dataKey = dataIslandData.DataKey;
            DataIslandData existed;
            if (TryGetImpl(dataKey, out existed))
            {
                if (dataIslandData.IsDataStatusSetted)
                {
                    if (existed.SelfDataStatus == DataStatus.Deleting)
                    {
                        // 取消删除
                        // 可能是新增或已存在，怎么恢复？
                        existed.SelfDataStatus = dataIslandData.SelfDataStatus;
                    }
                }
            }
            else
            {
                existed = GetOrCreateImpl(dataKey);
            }

            IEnumerator<KeyValuePair<string, object>> enumerator = dataIslandData.GetItems();
            while (enumerator.MoveNext())
            {
                existed[enumerator.Current.Key] = enumerator.Current.Value;
            }
        }


        /// <summary>
        /// 合并新增
        /// </summary>
        /// <param name="dataIslandData"></param>
        private void MergeNew(DataIslandData dataIslandData)
        {
            DataKey dataKey = dataIslandData.DataKey;
            DataIslandData existed;
            if (TryGetImpl(dataKey, out existed))
            {
                // 不应该存在已有数据
                throw new CodeException(String.Format("Unexpected exist data by {0}.", dataKey));
            }

            existed = GetOrCreateImpl(dataKey);
            existed.SelfDataStatus = DataStatus.New;
            IEnumerator<KeyValuePair<string, object>> enumerator = dataIslandData.GetItems();
            while (enumerator.MoveNext())
            {
                existed[enumerator.Current.Key] = enumerator.Current.Value;
            }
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
            if (indent > 0)
            {
                builder.Append(new String(' ', indent));
            }
            builder.AppendFormat("Creator = {0}", Creator).AppendLine();

            foreach(KeyValuePair<int, DataIslandDataDictionary> keyValuePair in dictionaries)
            {
                if (indent > 0)
                {
                    builder.Append(new String(' ', indent));
                }
                builder.AppendFormat("Sn = {0} ({1})", keyValuePair.Key, keyValuePair.Value.Values.Count).AppendLine();
                keyValuePair.Value.InspectImpl(builder, indent + 4);
            }
        }
    }
}
