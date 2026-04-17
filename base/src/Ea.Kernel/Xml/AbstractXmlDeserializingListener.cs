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

using System.Collections.Generic;
using System.Xml;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractXmlDeserializingListener : IXmlDeserializingListener
    {
        /// <summary>
        /// 是否支持自定义的反序列化
        /// </summary>
        public virtual bool IsInvokeCustomDeserializing
        {
            get { return false; }
        }

        /// <summary>
        /// 自定义反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        public virtual void CustomDeserialize(Kernel kernel, XmlDeserializer deserializer, XmlClass xmlClass, XmlReader reader, Stack<object> deserializeStack, object instance)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool IsInvokeInbuiltPropertiesDeserialized
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        public virtual void InbuiltPropertiesDeserialized(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool IsInvokeEnumerablePropertyDeserialized
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlProperty"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        /// <param name="propertyInstance"></param>
        public virtual void EnumerablePropertyDeserialized(Kernel kernel, XmlDeserializer deserializer, XmlEnumerableProperty xmlProperty, XmlReader reader, Stack<object> deserializeStack, object instance, object propertyInstance)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool IsInvokeObjectCreated
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        public virtual void ObjectCreated(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance)
        {
        }
    }
}