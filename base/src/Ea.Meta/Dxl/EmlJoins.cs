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

using Ea.Data;
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Ea.Dxl
{
    /// <summary>
    /// 关联数据
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("96937603-f538-45c3-ae04-8674d880907a")] //0376939638f5c345ae048674d880907a
    public class EmlJoins: IXmlSerialization
    {
        private readonly Dictionary<string, EmlDataTable> dictionary = new Dictionary<string, EmlDataTable>();

        /// <summary>
        /// 
        /// </summary>
        public ICollection<string> Keys
        {
            get { return dictionary.Keys; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public EmlDataTable this[string key]
        {
            get
            {
                ArgumentValidation.CheckEmpty(nameof(key), key);
                return dictionary[key];
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="emlData"></param>
        public void Add(string key, EmlDataTable emlData)
        {
            ArgumentValidation.CheckEmpty(nameof(key), key);
            ArgumentValidation.CheckNull(nameof(emlData), emlData);
            dictionary.Add(key, emlData);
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
        /// <param name="runningContext"></param>
        /// <param name="dataIslandTransaction"></param>
        /// <param name="startDataKey"></param>
        /// <param name="defaultDataStatus"></param>
        internal void AddToIsland(IRunningContext runningContext, IDataIslandTransaction dataIslandTransaction, DataKey startDataKey, DataStatus defaultDataStatus)
        {
            if (Count == 0)
            {
                return;
            }

            string startEntityName = runningContext.Service<IEntityService>().Get(startDataKey.EntitySn).Name;
            foreach(KeyValuePair<string, EmlDataTable> pair in dictionary)
            {
                if (pair.Value.Count == 0)
                {
                    continue;
                }

                JoinSequence joinSequence = JoinSequence.Parse(runningContext, startEntityName, pair.Key);
                if (joinSequence.Count != 1)
                {
                    throw new ArgumentOutOfRangeException(string.Format("{0} is invalid.", pair.Key));
                }

                AddToIsland(runningContext, dataIslandTransaction, startDataKey, joinSequence, pair.Value, defaultDataStatus);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIslandTransaction"></param>
        /// <param name="startDataKey"></param>
        /// <param name="joinSequence"></param>
        /// <param name="emlDataTable"></param>
        /// <param name="defaultDataStatus"></param>
        private void AddToIsland(IRunningContext runningContext, IDataIslandTransaction dataIslandTransaction, DataKey startDataKey, JoinSequence joinSequence, EmlDataTable emlDataTable, DataStatus defaultDataStatus)
        {
            JoinSegment joinSegment = joinSequence.First;
            foreach(EmlData emlData in emlDataTable)
            {
                DataKey dataKey = emlData.AddToIsland(runningContext, dataIslandTransaction, joinSequence.EndEntity, defaultDataStatus);
                // 负向关系时，填入开始数据标识
                if (joinSegment.IsNegative)
                {
                    if (joinSegment.Sicite != null)
                    {
                        dataIslandTransaction.Set(dataKey, joinSegment.Sicite.LocalIdFieldName, startDataKey.Id);
                    }
                    else if (joinSegment.Bicite != null)
                    {
                        dataIslandTransaction.Set(dataKey, joinSegment.Bicite.LocalIdFieldName, startDataKey.Id);
                        dataIslandTransaction.Set(dataKey, joinSegment.Bicite.LocalTargetFieldName, startDataKey.EntitySn);
                    }
                    else
                    {
                        throw new NotSupportedException(joinSequence.ToString());
                    }
                }
            }
        }

        #region IXmlSerialization 接口实现

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="writer"></param>
        /// <param name="tagName"></param>
        /// <param name="instance"></param>
        void IXmlSerialization.Serialize(Kernel kernel, XmlSerializer serializer, XmlClass xmlClass, XmlWriter writer, string tagName, object instance)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="reader"></param>
        /// <param name="instance"></param>
        void IXmlSerialization.Deserialize(Kernel kernel, XmlDeserializer deserializer, XmlClass xmlClass, XmlReader reader, object instance)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="cloner"></param>
        /// <param name="xmlClass"></param>
        /// <param name="target"></param>
        void IXmlSerialization.Clone(Kernel kernel, XmlCloner cloner, XmlClass xmlClass, object target)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        /// <param name="value"></param>
        void IXmlSerialization.Serialize(Kernel kernel, JsonSerializer serializer, XmlClass xmlClass, JsonObject json, object value)
        {
            JsonDictionary jsonDict = json.As<JsonDictionary>();
            foreach (KeyValuePair<string, EmlDataTable> pair in dictionary)
            {
                JsonArray dataJson = new JsonArray();
                jsonDict.Add(pair.Key, dataJson);
                foreach(EmlData emlDataItem in pair.Value)
                {
                    JsonDictionary dataItemJson = new JsonDictionary();
                    dataJson.Add(dataItemJson);
                    serializer.Serialize(kernel, dataItemJson, emlDataItem);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        void IXmlSerialization.Deserialize(Kernel kernel, JsonDeserializer deserializer, XmlClass xmlClass, JsonObject json)
        {
            foreach (KeyValuePair<string, JsonObject> pair in json.As<JsonDictionary>())
            {
                if (pair.Key == XmlClass.PROPERTY_TYPE_ID)
                {
                    continue;
                }

                EmlDataTable emlData = new EmlDataTable();
                Add(pair.Key, emlData);
                foreach (JsonDictionary dataItemJson in pair.Value.As<JsonArray>())
                {
                    emlData.Add(deserializer.Deserialize<EmlData>(kernel, dataItemJson));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="target"></param>
        void IXmlSerialization.FillSample(Kernel kernel, XmlClassPool xmlClassPool, object target)
        {
            EmlDataTable ed1 = new EmlDataTable();
            EmlDataTable ed2 = new EmlDataTable();
            FillSample(kernel, xmlClassPool, ed1);
            FillSample(kernel, xmlClassPool, ed2);
            Add("Key1", ed1);
            Add("Key2", ed2);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="emlData"></param>
        private void FillSample(Kernel kernel, XmlClassPool xmlClassPool, EmlDataTable emlData)
        {
            for(int i = 0; i < 2; i++)
            {
                EmlData emlDataItem = new EmlData();
                emlDataItem.Fields = new EmlFields();
                emlDataItem.Joins = new EmlJoins();
                //xmlClassPool.Get(emlDataItem.GetType()).FillSample(kernel, xmlClassPool, emlDataItem);
                //emlDataItem.Joins = null;
                emlData.Add(emlDataItem);
            }
        }

        #endregion
    }
}
