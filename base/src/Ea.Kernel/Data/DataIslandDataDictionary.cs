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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ProtoContract]
    internal sealed class DataIslandDataDictionary
    {
        [ProtoMember(1)]
        private readonly Dictionary<Comb, DataIslandData> dictionary = new Dictionary<Comb, DataIslandData>();

        /// <summary>
        /// 
        /// </summary>
        private DataIslandDataDictionary()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        internal DataIslandDataDictionary(int sn)
        {
            Sn = sn;
        }

        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(2)]
        public int Sn
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out DataIslandData data)
        {
            return dictionary.TryGetValue(id, out data);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DataIslandData Create(Comb id)
        {
            try
            {
                DataIslandData data;
                dictionary.Add(id, data = new DataIslandData(new DataKey(Sn, id)));
                return data;
            }
            catch(Exception ex)
            {
                throw new DataIslandException(string.Format("Fail to create data {0}.{1} into data island.", Sn, id), ex);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DataIslandData EnsureGet(Comb id)
        {
            DataIslandData data;
            if (!dictionary.TryGetValue(id, out data))
            {
                dictionary.Add(id, data = new DataIslandData(new DataKey(Sn, id)));
            }
            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="itemName"></param>
        /// <param name="itemValue"></param>
        public void Set(Comb id, string itemName, object itemValue)
        {
            DataIslandData data;
            if (!dictionary.TryGetValue(id, out data))
            {
                dictionary.Add(id, data = new DataIslandData(new DataKey(Sn, id)));
            }
            data[itemName] = itemValue;
        }

        /// <summary>
        /// 从字典中去掉指定Id的数据
        /// </summary>
        /// <param name="id"></param>
        public void Remove(Comb id)
        {
            dictionary.Remove(id);
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<DataIslandData> Values
        {
            get { return dictionary.Values; }
        }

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
            string surfix = new String(' ', Math.Max(0, indent));
            builder.Append(surfix).AppendFormat("Sn = {0} Count = {1}", Sn, dictionary.Count).AppendLine();

            surfix = new String(' ', Math.Max(0, indent + 4));
            foreach (KeyValuePair<Comb, DataIslandData> keyValuePair in dictionary)
            {
                builder.Append(surfix)
                    .AppendFormat("Id = {0}", keyValuePair.Key).AppendLine();
                keyValuePair.Value.InspectImpl(builder, indent + 8);
            }
        }
    }
}
