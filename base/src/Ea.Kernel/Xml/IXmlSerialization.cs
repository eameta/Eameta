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
using System.Text;
using System.Xml;
using Ea.Json;

namespace Ea.Xml
{
    /// <summary>
    /// 自定义的Xml序列化（反序列化）接口
    /// </summary>
    public interface IXmlSerialization
    {
        /// <summary>
        /// 自定义的Xml序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="writer"></param>
        /// <param name="tagName"></param>
        /// <param name="instance"></param>
        void Serialize(Kernel kernel, XmlSerializer serializer, XmlClass xmlClass, XmlWriter writer, string tagName, object instance);

        /// <summary>
        /// 自定义的Xml反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="reader"></param>
        /// <param name="instance"></param>
        void Deserialize(Kernel kernel, XmlDeserializer deserializer, XmlClass xmlClass, XmlReader reader, object instance);

        /// <summary>
        /// 自定义克隆
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="cloner"></param>
        /// <param name="xmlClass"></param>
        /// <param name="target"></param>
        void Clone(Kernel kernel, XmlCloner cloner, XmlClass xmlClass, object target);

        /// <summary>
        /// 自定义的Json序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        /// <param name="value"></param>
        void Serialize(Kernel kernel, JsonSerializer serializer, XmlClass xmlClass, JsonObject json, object value);

        /// <summary>
        /// 自定义的Json反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        void Deserialize(Kernel kernel, JsonDeserializer deserializer, XmlClass xmlClass, JsonObject json);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="target"></param>
        void FillSample(Kernel kernel, XmlClassPool xmlClassPool, object target);
    }
}
