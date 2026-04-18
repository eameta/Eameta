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
using System.Text;
using Ea.Concurrent;
using Ea.Json;
using Ea.Security;
using Ea.Serialization;
using ProtoBuf;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ProtoContract]
    internal sealed class EdataInternal : ICloneable
    {
        [ProtoMember(1)]
        private DataStatus status = DataStatus.Existing;
        [ProtoMember(2)]
        private bool saved;
        [ProtoMember(3)]
        private DataStatus? originalStatus;

        [ProtoMember(4)]
        private string entityName;
        [ProtoMember(5)]
        private int entitySn;
        [ProtoMember(6)]
        private bool skipUpdatingCheck;
        [ProtoMember(7)]
        private bool isUpdated;

        private object[] currents;
        private object[] originals;

        private string hash;
        private BitArray bits;

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        internal EdataInternal()
        {
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="status"></param>
        public EdataInternal(Entity entity, DataStatus status)
        {
            ArgumentValidation.CheckNull(nameof(entity), entity);

            int count = entity.Fields.Count;

            entityName = entity.Name;
            entitySn = entity.Sn;
            currents = new object[count];
            originals = new object[count];
            this.status = status;

            // 设置初始值
            int fieldIndex = 0;
            foreach (EntityField field in entity.Fields)
            {
                currents[fieldIndex++] = field.InitialObjectValue;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(8)]
        private byte[] CurrentsBytes
        {
            get { return currents == null ? null: BaseTypeUtil.GetBytes(currents); }
            set { currents = BaseTypeUtil.GetObjects(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(9)]
        private byte[] OriginalsBytes
        {
            get { return originals == null ? null: BaseTypeUtil.GetBytes(originals); }
            set { originals = BaseTypeUtil.GetObjects(value); }
        }

        /// <summary>
        /// 实体名
        /// </summary>
        public string EntityName
        {
            get { return entityName; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal DataStatus OriginalStatus => originalStatus.HasValue ? originalStatus.Value : status;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal object[] GetValues()
        {
            return currents;
        }

        /// <summary>
        /// 获取多值数组
        /// </summary>
        /// <param name="indexes"></param>
        /// <returns></returns>
        internal object[] GetValues(int[] indexes)
        {
            object[] results = new object[indexes.Length];
            for (int i = 0; i < indexes.Length; i++)
            {
                int index = indexes[i];
                results[i] = currents[index];
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dirties"></param>
        /// <returns></returns>
        internal bool GetDirties(out bool[] dirties)
        {
            dirties = new bool[originals.Length];
            bool hasDirty = false;
            for (int i = 0; i < originals.Length; i++)
            {
                bool dirty = (originals[i] != null);
                if (dirty)
                {
                    dirties[i] = true;
                    hasDirty = true;
                }
            }
            return hasDirty;
        }

        /// <summary>
        /// 索引方式存取
        /// </summary>
        public object this[int index]
        {
            get { return currents[index]; }
            set { SetValue(index, value); }
        }

        /// <summary>
        /// 设置值
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        private void SetValue(int index, object value)
        {
            if (SkipUpdatingCheck)
            {
                currents[index] = value;
                return;
            }

            object original = originals[index];
            if (Equals(original, value))
            {
                // 设置回初始值
                currents[index] = value;
                originals[index] = null;
                isUpdated = CalculateUpdated();
                hash = null;
                bits = null;
                return;
            }

            object current = currents[index];
            if (!Equals(current, value))
            {
                currents[index] = value;
                if (originals[index] == null)
                {
                    // 初次更改的情况
                    originals[index] = current;
                }
                isUpdated = true;
                hash = null;
                bits = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public BitArray Bits
        {
            get { return bits ??= CreateBits(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private BitArray CreateBits()
        {
            BitArray bitArray = new BitArray(originals.Length);
            for (int i = 0; i < originals.Length; i++)
            {
                if (originals[i] != null)
                {
                    bitArray[i] = true;
                }
            }
            return bitArray;
        }

        /// <summary>
        /// 计算是否发生更新
        /// </summary>
        /// <returns></returns>
        private bool CalculateUpdated()
        {
            for (int i = 0; i < originals.Length; i++)
            {
                if (originals[i] != null)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 是否发生过更新
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        internal bool IsUpdated(int index)
        {
            return originals != null && originals[index] != null;
        }

        /// <summary>
        /// 是否发生过更新
        /// </summary>
        internal bool IsUpdated()
        {
            return isUpdated;
        }

        /// <summary>
        /// 所持有的对象数量
        /// </summary>
        public int Count
        {
            get { return currents.Length; }
        }

        /// <summary>
        /// 实体编号
        /// </summary>
        public int EntitySn
        {
            get { return entitySn; }
        }

        /// <summary>
        /// 
        /// </summary>
        public DataStatus Status
        {
            get { return status; }
            set
            {
                if (status != value)
                {
                    if (originalStatus == null)
                    {
                        originalStatus = status;
                    }
                    status = value;
                }
            }
        }

        /// <summary>
        /// 数据状态是否发生变化
        /// </summary>
        /// <returns></returns>
        internal bool IsStatusChanged()
        {
            return originalStatus.HasValue && originalStatus.Value != status;
        }

        /// <summary>
        /// 是否已保存（是否已执行持久化，如：已新增、已修改、已删除）
        /// </summary>
        public bool Saved
        {
            get { return saved; }
            set { saved = value; }
        }

        /// <summary>
        /// 是否跳过检查更新（在从数据库填充数据时建议开启，待填充完成后关闭，这样可以提高性能）
        /// </summary>
        internal bool SkipUpdatingCheck
        {
            get { return skipUpdatingCheck; }
            set { skipUpdatingCheck = value; }
        }

        /// <summary>
        /// 获取根据内容计算的哈希值
        /// </summary>
        internal string Hash
        {
            get { return ConcurrentInitializer<string>.EnsureInitialized(ref hash, CalculateHash); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string CalculateHash()
        {
            // 这里采用Base64编码，因为Base64的性能最好
            return HashUtil.Compute(HashType.Sha1, BinaryFormatType.Base64, SimpleSerialization.GetBytes(currents));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal BitArray GetUpdatedFields()
        {
            BitArray array = new BitArray(Count);
            if (!isUpdated)
            {
                return array;
            }

            for (int i = 0; i < originals.Length; i++)
            {
                if (originals[i] != null)
                {
                    array.Set(i, true);
                }
            }
            return array;
        }

        /// <summary>
        /// 获取初始值（即未更改前的值）
        /// </summary>
        /// <returns></returns>
        internal EdataInternal GetOriginal()
        {
            EdataInternal edataInternal = new EdataInternal();
            edataInternal.entityName = entityName;
            edataInternal.entitySn = entitySn;
            edataInternal.status = originalStatus != null ? originalStatus.Value : status;

            edataInternal.currents = (object[]) currents.Clone();
            edataInternal.originals = new object[currents.Length];
            if (isUpdated)
            {
                for (int i = 0; i < originals.Length; i++)
                {
                    if (originals[i] != null)
                    {
                        edataInternal.currents[i] = originals[i];
                    }
                }
            }

            return edataInternal;
        }

        #region ICloneable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public EdataInternal Clone()
        {
            EdataInternal clone = new EdataInternal();
            clone.entityName = entityName;
            clone.entitySn = entitySn;
            clone.currents = (object[]) currents.Clone();
            clone.originals = (object[]) originals.Clone();
            clone.status = status;
            clone.originalStatus = originalStatus;
            clone.isUpdated = isUpdated;
            clone.hash = hash;
            return clone;
        }

        /// <summary>
        /// 克隆（浅表复制，只是复制了容器）
        /// </summary>
        /// <returns>作为此实例副本的新对象。</returns>
        object ICloneable.Clone()
        {
            return Clone();
        }

        #endregion

        /// <summary>
        /// 清除历史
        /// </summary>
        internal void ClearHistory()
        {
            originals = new object[originals.Length];
            isUpdated = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        internal JsonDictionary ToKeyValueJson(Kernel kernel, Entity entity)
        {
            JsonDictionary dictionary = new JsonDictionary();
            for (int i = 0; i < currents.Length; i++)
            {
                object value = currents[i];
                if (value is bool)
                {
                    // 特殊处理布尔，因为布尔无歧义及精度问题
                    dictionary.Add(entity.Fields[i].Name, value);
                }
                else
                {
                    dictionary.Add(entity.Fields[i].Name, kernel.Plain.Serialize(value));
                }
            }
            return dictionary;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        internal PlainDictionary Diff(Entity entity)
        {
            PlainDictionary dictionary = new PlainDictionary();
            for (int i = 0; i < originals.Length; i++)
            {
                if (originals[i] != null)
                {
                    dictionary[entity.Fields[i].Name] = currents[i];
                }
            }
            return dictionary;
        }

        /// <summary>
        /// 获取键值对方式的值内容
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        internal PlainDictionary ToKeyValuePairs(Entity entity)
        {
            PlainDictionary dictionary = new PlainDictionary();
            for (int i = 0; i < currents.Length; i++)
            {
                dictionary[entity.Fields[i].Name] = currents[i];
            }
            return dictionary;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        internal string InspectDiff(Entity entity)
        {
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < originals.Length; i++)
            {
                if (originals[i] != null)
                {
                    string fieldName = entity.Fields[i].Name;
                    builder.Append(fieldName).Append(": ").Append(originals[i]).Append(" -> ").Append(currents[i]).AppendLine();
                }
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        internal string Inspect(Entity entity)
        {
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < originals.Length; i++)
            {
                string fieldName = entity.Fields[i].Name;
                builder.Append(fieldName).Append(": ").Append(currents[i]).AppendLine();
            }
            return builder.ToString();
        }
    }
}