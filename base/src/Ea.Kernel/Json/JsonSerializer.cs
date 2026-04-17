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
using Ea.Xml;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class JsonSerializer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="classPool"></param>
        /// <param name="ignoreTypeId"></param>
        public JsonSerializer(XmlClassPool classPool, bool ignoreTypeId)
            : this(classPool, ignoreTypeId, null)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classPool"></param>
        /// <param name="ignoreTypeId"></param>
        /// <param name="listener"></param>
        public JsonSerializer(XmlClassPool classPool, bool ignoreTypeId, IJsonSerializingListener listener)
        {
            ArgumentValidation.CheckNull(nameof(classPool), classPool);
            ClassPool = classPool;
            IgnoreTypeId = ignoreTypeId;
            Listener = listener;
        }

        /// <summary>
        /// 
        /// </summary>
        public XmlClassPool ClassPool
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IgnoreTypeId
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public IJsonSerializingListener Listener
        {
            get;
        }

        /// <summary>
        /// 启用备注
        /// </summary>
        public bool EnableComment
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="json"></param>
        /// <param name="value"></param>
        public void Serialize(Kernel kernel, JsonDictionary json, object value)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(json), json);
            ArgumentValidation.CheckNull(nameof(value), value);
            InternalSerialize(kernel, json, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        public JsonDictionary Serialize(Kernel kernel, object value)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(value), value);
            JsonDictionary json = new JsonDictionary();
            InternalSerialize(kernel, json, value);
            return json;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="json"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        internal void InternalSerialize(Kernel kernel, JsonDictionary json, object value)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
            Debug.AssertIsNotNull(json);
            Debug.AssertIsNotNull(value);
#endif

            Type valueType = value.GetType();
            if (valueType.IsEnum)
            {
                throw new NotSupportedException();
            }

            XmlClass xmlClass = ClassPool.Get(valueType);
            if (Listener != null && Listener.IsInvokeCustomSerializing)
            {
                Listener.CustomSerialize(kernel, this, xmlClass, json, value);
            }
            else
            {
                xmlClass.InternalSerialize(kernel, this, json, value);
            }
        }
    }
}
