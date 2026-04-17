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
using Ea.Properties;
using Ea.Xml;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class JsonDeserializer
    {
        private readonly XmlClassPool classPool;
        private readonly IJsonDeserializingListener listener;
        private readonly List<Exception> exceptions = new List<Exception>(); 

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classPool"></param>
        public JsonDeserializer(XmlClassPool classPool): this(classPool, null)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classPool"></param>
        /// <param name="listener"></param>
        public JsonDeserializer(XmlClassPool classPool, IJsonDeserializingListener listener)
        {
            ArgumentValidation.CheckNull(nameof(classPool), classPool);
            this.classPool = classPool;
            this.listener = listener;
        }

        /// <summary>
        /// 
        /// </summary>
        public XmlClassPool ClassPool
        {
            get { return classPool; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IJsonDeserializingListener Listener
        {
            get { return listener; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasException
        {
            get { return exceptions.Count > 0; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<Exception> GetExceptions()
        {
            return exceptions.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="exception"></param>
        public void RegisterException(Exception exception)
        {
            if (exception != null)
            {
                exceptions.Add(exception);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool SkipError
        {
            get { return false; }
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        public T Deserialize<T>(Kernel kernel, JsonDictionary json)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(json), json);
            return (T) InternalDeserialize(kernel, json, typeof(T));
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        public object Deserialize(Kernel kernel, JsonDictionary json)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(json), json);                                                                                                                                            
            return InternalDeserialize(kernel, json, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="json"></param>
        /// <param name="possibleType">可能的类型，允许为空</param>
        /// <returns></returns>
        internal object InternalDeserialize(Kernel kernel, JsonObject json, Type possibleType)
        {
            XmlClass xmlClass = null;

            if (json is JsonDictionary)
            {
                string typeIdString = json.As<JsonDictionary>().GetValue<string>(XmlClass.PROPERTY_TYPE_ID, null);
                if (typeIdString != null)
                {
                    // 获取显式声明的类型标识
                    Comb typeId = Plain.DeserializeComb(typeIdString);
                    xmlClass = classPool.Get(typeId);
                }
            }

            if (xmlClass == null)
            {
                if (possibleType == null)
                {
                    throw new XmlException(Resources.Ex_Ea_Xml_JsonDeserializer_NotFoundByTypeId);
                }

                // 有外部分析接口时，采用分析接口进行分析
                IJsonDeserializingTypeDetector detector;
                if (classPool.TryGetJsonDeserializingTypeDetector(possibleType, out detector))
                {
                    Type type = detector.Detect(kernel, this, json);
                    if (type != null)
                    {
                        xmlClass = classPool.Get(type);
                    }
                }

                if (xmlClass == null && !classPool.TryGet(possibleType, out xmlClass))
                {
                    throw new XmlException(string.Format(Resources.Ex_Ea_Xml_JsonDeserializer_CanNotDetectType2, possibleType.FullName));
                }

            }

            object instance = kernel.CreateInstance(xmlClass.Type);
            xmlClass.InternalDeserialize(kernel, this, json, instance);

            return instance;
        }
    }
}