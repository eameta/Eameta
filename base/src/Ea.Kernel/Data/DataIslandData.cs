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

using Ea.Json;
using ProtoBuf;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数据岛的数据
    /// </summary>
    [DebuggerDisplayAttribute("{DataStatus} ({this." + nameof(items) + ".Count} items)")]
    [ProtoContract(IgnoreListHandling = true)]
    public class DataIslandData: IEnumerable<KeyValuePair<string, object>>
    {
        /// <summary>
        /// 空值项，仅
        /// </summary>
        internal readonly static object EmptyValue = new object();

        private readonly DataIslandData parent;
        private Dictionary<string, object> items = new Dictionary<string, object>();
        [ProtoMember(2)]
        private DataStatus? dataStatus;

        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(3)]
        private byte[] ItemsBytes
        {
            get { return  items == null ? null : BaseTypeUtil.GetBytes<string>(items); }
            set { items = BaseTypeUtil.GetDictionary<string>(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        private DataIslandData()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        internal DataIslandData(DataKey dataKey)
        {
            DataKey = dataKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        internal DataIslandData(DataIslandData parent)
        {
            this.parent = parent;
            DataKey = parent.DataKey;
        }

        /// <summary>
        /// 序号
        /// </summary>
        public virtual int Sn
        {
            get { return DataKey.EntitySn; }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual Comb Id
        {
            get { return DataKey.Id; }
        }

        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(1)]
        public virtual DataKey DataKey
        {
            get;
            private set;
        }

        /// <summary>
        /// 本级数据状态，表示数据变化，无变化时尽量不要设置
        /// </summary>
        public virtual DataStatus SelfDataStatus
        {
            get
            {
                if (dataStatus != null)
                {
                    return dataStatus.Value;
                }
                return DataStatus.Existing;
            }
            set { dataStatus = value; }
        }

        /// <summary>
        /// 合并了所有父级得出的数据状态
        /// </summary>
        public virtual DataStatus DataStatus
        {
            get
            {
                if (Saved)
                {
                    if (dataStatus != null && dataStatus.Value == DataStatus.Deleting)
                    {
                        return DataStatus.Deleting;
                    }
                    return DataStatus.Existing;
                }
                if (dataStatus != null)
                {
                    return dataStatus.Value;
                }
                if (Parent != null)
                {
                    return Parent.DataStatus;
                }
                return DataStatus.Existing;
            }
        }

        /// <summary>
        /// 是否已设置状态
        /// </summary>
        public virtual bool IsDataStatusSetted
        {
            get { return dataStatus != null; }
        }

        /// <summary>
        /// 在继承链中是否存在新增状态（即该数据是否是新增的数据）
        /// </summary>
        public bool IsNew
        {
            get
            {
                if (DataStatus == DataStatus.New)
                {
                    return true;
                }

                if (Parent != null)
                {
                    return Parent.IsNew;
                }
                return false;
            }
        }

        /// <summary>
        /// 是否已保存到数据库
        /// </summary>
        [ProtoMember(4)]
        public bool Saved
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 
        /// </summary>
        public virtual Dictionary<string, object> Items
        {
            get => items;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual int Count
        {
            get { return items.Count; }
        }

        /// <summary>
        /// 是否含有指定项
        /// </summary>
        /// <param name="itemName"></param>
        /// <returns></returns>
        public bool ContainsItem(string itemName)
        {
            return items.ContainsKey(itemName);
        }

        /// <summary>
        /// 删除项（只删除本级）
        /// </summary>
        /// <param name="itemName"></param>
        /// <returns></returns>
        public virtual bool RemoveItem(string itemName)
        {
            return items.Remove(itemName);
        }

        /// <summary>
        /// 获取或设置值
        /// </summary>
        /// <param name="itemName"></param>
        /// <returns></returns>
        public virtual object this[string itemName]
        {
            get
            {
                object itemValue;
                if (items.TryGetValue(itemName, out itemValue))
                {
                    return itemValue == EmptyValue ? null: itemValue;
                }
                if (parent != null)
                {
                    return parent[itemName];
                }
                return null;
            }
            set 
            {
                if (parent != null)
                {
                    // 有上级项时，本级设置特殊空值，等待最终合并后删除
                    object parentItemValue = parent[itemName];
                    if (parentItemValue == value)
                    {
                        // 本级值与上级值相同，确保删除本级项，直接继承上级的值
                        items.Remove(itemName);
                    }
                    else
                    {
                        items[itemName] = value ?? EmptyValue;
                    }
                }
                else
                {
                    if (value == null)
                    {
                        items.Remove(itemName);
                    }
                    else
                    {
                        items[itemName] = value;
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual DataIslandData Parent
        {
            get { return parent; }
        }

        /// <summary>
        /// 比较值是否相等
        /// </summary>
        /// <param name="itemName"></param>
        /// <param name="compareValue"></param>
        /// <returns></returns>
        public virtual bool Compare(string itemName, object compareValue)
        {
            object value = this[itemName];
            return object.Equals(value, compareValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isIncludeParent"></param>
        /// <returns></returns>
        public virtual JsonDictionary ToJson(bool isIncludeParent)
        {
            JsonDictionary json = new JsonDictionary();
            WriteToJson(json, isIncludeParent);
            return json;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="json"></param>
        /// <param name="isIncludeParent"></param>
        private void WriteToJson(JsonDictionary json, bool isIncludeParent)
        {
            foreach(KeyValuePair<string, object> nameValue in items)
            {
                if (json.Contains(nameValue.Key))
                {
                    continue;
                }

                object value = nameValue.Value;
                if (value is decimal)
                {
                    value = value.ToString();
                }
                else if (value is DateTime dateTime)
                {
                    value = Plain.Serialize(dateTime);
                }
                json.Add(nameValue.Key, value);
            }
            if (isIncludeParent && parent != null)
            {
                parent.WriteToJson(json, isIncludeParent);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerator<KeyValuePair<string, object>> GetItems()
        {
            return items.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<KeyValuePair<string, object>> GetKeyValues()
        {
            return items;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal virtual DataIslandData AsReadOnly()
        {
            return new ReadOnlyWrapper(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
        {
            return new Enumerator(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(this);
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
            string surfix = new String(' ', Math.Max(0, indent));
            builder.Append(surfix).AppendFormat("Sn = {0} Id = {1} Status = {2}{3}", Sn, Id, dataStatus?.ToString(), Saved ? " Saved": String.Empty).AppendLine();

            surfix = new String(' ', Math.Max(0, indent + 4));
            foreach (KeyValuePair<string, object> keyValuePair in this)
            {
                builder.Append(surfix)
                    .AppendFormat("{0}{1}: {2}", items.ContainsKey(keyValuePair.Key) ? String.Empty : "*", keyValuePair.Key, keyValuePair.Value).AppendLine();
            }
        }

        #region 枚举器

        private class Enumerator : IEnumerator<KeyValuePair<string, object>>
        {
            private DataIslandData root;
            private Stack<DataIslandData> stack;
            private IEnumerator<KeyValuePair<string, object>> currentEnumerator;

            private KeyValuePair<string, object> current;
            private HashSet<string> enumerated = new HashSet<string>();

            public Enumerator(DataIslandData data)
            {
                root = data;
                Reset();
            }

            /// <summary>
            /// 深度遍历
            /// </summary>
            /// <param name="stack"></param>
            /// <param name="current"></param>
            private static void DeepRecurse(Stack<DataIslandData> stack, DataIslandData current)
            {
                if (current.Parent != null)
                {
                    DeepRecurse(stack, current.Parent);
                }
                stack.Push(current);
            }

            public KeyValuePair<string, object> Current { get { return current; } }

            object IEnumerator.Current { get { return current; } }

            public void Dispose()
            {
            }

            public bool MoveNext()
            {
                if (currentEnumerator == null)
                {
                    currentEnumerator = ((DataIslandData)stack.Pop()).Items.GetEnumerator();
                }

                do
                {
                    if (currentEnumerator.MoveNext())
                    {
                        if (enumerated.Contains(currentEnumerator.Current.Key))
                        {
                            continue;
                        }
                        else
                        {
                            current = currentEnumerator.Current;
                            enumerated.Add(current.Key);
                            return true;
                        }
                    }
                    else
                    {
                        if (stack.Count == 0)
                        {
                            return false;
                        }
                        else
                        {
                            currentEnumerator = ((DataIslandData)stack.Pop()).Items.GetEnumerator();
                        }
                    }
                } while (true);
            }

            public void Reset()
            {
                stack = new Stack<DataIslandData>();
                DeepRecurse(stack, root);
                currentEnumerator = null;
                enumerated.Clear();
            }
        }

        #endregion

        #region 只读封装

        /// <summary>
        /// 只读封装
        /// </summary>
        private sealed class ReadOnlyWrapper: DataIslandData, IEnumerable<KeyValuePair<string, object>>
        {
            private readonly DataIslandData actual;

            public ReadOnlyWrapper(DataIslandData actual)
            {
                this.actual = actual;
            }

            public override bool Compare(string itemName, object compareValue)
            {
                return actual.Compare(itemName, compareValue);
            }

            public override Dictionary<string, object> Items => actual.Items;

            public override int Count => actual.Count;

            public override DataKey DataKey => actual.DataKey;

            public override Comb Id => actual.Id;

            public override DataStatus SelfDataStatus { get => actual.SelfDataStatus; set => throw new NotSupportedException(); }

            public override DataStatus DataStatus => actual.DataStatus;

            public override IEnumerator<KeyValuePair<string, object>> GetItems()
            {
                return actual.GetItems();
            }

            public override IEnumerable<KeyValuePair<string, object>> GetKeyValues()
            {
                return actual.GetKeyValues();
            }

            public override bool IsDataStatusSetted => actual.IsDataStatusSetted;

            public override bool RemoveItem(string itemName)
            {
                throw new NotSupportedException();
            }

            public override DataIslandData Parent => actual.Parent == null ? null : new ReadOnlyWrapper(actual.parent);

            public override int Sn => actual.Sn;

            public override object this[string itemName] { get => actual[itemName]; set => throw new NotSupportedException(); }

            public override JsonDictionary ToJson(bool isIncludeParent)
            {
                return actual.ToJson(isIncludeParent);
            }

            internal override DataIslandData AsReadOnly()
            {
                return this;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
            {
                return new Enumerator(actual);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            IEnumerator IEnumerable.GetEnumerator()
            {
                return new Enumerator(actual);
            }
        }

        #endregion
    }
}
