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
using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml;
using Ea.Json;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("93d77403-4f64-4266-8460-31b4ad78722a")] //0374d793644f6642846031b4ad78722a
    public abstract class XmlProperty
    {
        private static readonly Type XmlIgnoreIfAttributeType = typeof (XmlIgnoreStaticIfAttribute);
        private static readonly Type XmlIgnoreDynamicAttributeType = typeof(XmlIgnoreDynamicAttribute);
        private static readonly Type XmlIgnoreValueAttributeType = typeof(XmlIgnoreValueAttribute);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlClass"></param>
        /// <param name="propertyInfo"></param>
        /// <param name="isNullable"></param>
        protected XmlProperty(XmlClass xmlClass, PropertyInfo propertyInfo, bool isNullable)
        {
            XmlClass = xmlClass;
            PropertyInfo = propertyInfo;
            Name = propertyInfo.Name;
            IsNullable = isNullable;
            DataType = isNullable ? propertyInfo.PropertyType.GetGenericArguments()[0] : propertyInfo.PropertyType;

            object[] attrs = propertyInfo.GetCustomAttributes(XmlIgnoreIfAttributeType, false);
            if(attrs.Length == 1)
            {
                XmlIgnoreStaticIfAttribute ignoreIfAttr = (XmlIgnoreStaticIfAttribute) attrs[0];
                IgnorePredictType = ignoreIfAttr.PredictType;
            }

            attrs = propertyInfo.GetCustomAttributes(XmlIgnoreDynamicAttributeType, false);
            if (attrs.Length == 1)
            {
                XmlIgnoreDynamicAttribute ignoreDynamicAttr = (XmlIgnoreDynamicAttribute) attrs[0];
                IgnoreDynamicPredictType = ignoreDynamicAttr.PredictType;
            }

            attrs = propertyInfo.GetCustomAttributes(XmlIgnoreValueAttributeType, false);
            if (attrs.Length == 1)
            {
                XmlIgnoreValueAttribute ignoreValueAttr = (XmlIgnoreValueAttribute)attrs[0];
                IgnoreValue = ignoreValueAttr.Value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public XmlClass XmlClass
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public PropertyInfo PropertyInfo
        {
            get;
        }

        /// <summary>
        /// 是否是Nullable的泛型类型
        /// </summary>
        public bool IsNullable
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type DataType
        {
            get;
        }

        /// <summary>
        /// 实现 <see cref="IXmlIgnoreStaticPredict"/> 接口类型
        /// </summary>
        public Type IgnorePredictType
        {
            get;
        }

        /// <summary>
        /// 实现 <see cref="IXmlIgnoreDynamicPredict"/> 接口类型
        /// </summary>
        public Type IgnoreDynamicPredictType
        {
            get;
        }

        /// <summary>
        /// 等于本值时忽略属性（不序列化）
        /// </summary>
        public object IgnoreValue
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="inherit"></param>
        /// <param name="attr"></param>
        /// <returns></returns>
        public bool TryGetCustomAttribute<T>(bool inherit, out T attr)
        {
            object[] attrs = PropertyInfo.GetCustomAttributes(typeof(T), inherit);
            if (attrs.Length == 0)
            {
                attr = default(T);
                return false;
            }

            attr = (T)attrs[0];
            return true;
        }

        /// <summary>
        /// 加入注释，主要用于文档说明
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="json"></param>
        protected void AddJsonComment(Kernel kernel, JsonSerializer serializer, JsonObject json)
        {
            if (serializer.EnableComment)
            {
                string displayName = kernel.Resource.GetPropertyString(XmlClass.Type, Name) ?? Name;
                string typeName = GetTypeName(kernel);
                string comment = kernel.Resource.GetPropertyComment(XmlClass.Type, Name);
                if (comment != null)
                {
                    json.AddValue("?" + Name, string.Format("{0} {1} {2}", displayName, typeName, comment));
                }
                else
                {
                    json.AddValue("?" + Name, string.Format("{0} {1}", displayName, typeName));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        protected virtual string GetTypeName(Kernel kernel)
        {
            return String.Format("{{{0}}}", DataType.Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        /// <returns></returns>
        public object GetValue(object instance)
        {
            try
            {
                return PropertyInfo.GetGetMethod().Invoke(instance, null);
            }
            catch(Exception ex)
            {
                throw new XmlException(string.Format("Fail to get property {0} value at type {1}.", Name, XmlClass.Type.FullName), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        /// <param name="value"></param>
        public void SetValue(object instance, object value)
        {
            try
            {
                PropertyInfo.GetSetMethod().Invoke(instance, new object[] { value });
            }
            catch (Exception ex)
            {
                throw new XmlException(string.Format("Fail to set property {0} value at type {1}.", Name, XmlClass.Type.FullName), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="writer"></param>
        /// <param name="instance"></param>
        internal abstract void Serialize(Kernel kernel, XmlSerializer serializer, XmlWriter writer, object instance);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        internal abstract void Serialize(Kernel kernel, JsonSerializer serializer, JsonObject json, object instance);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        internal abstract void Deserialize(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        internal abstract void Deserialize(Kernel kernel, JsonDeserializer deserializer, JsonNode json, object instance);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="cloner"></param>
        /// <param name="source"></param>
        /// <param name="target"></param>
        internal abstract void Clone(Kernel kernel, XmlCloner cloner, object source, object target);

        /// <summary>
        /// 填充范例数据
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="target"></param>
        internal abstract void FillSample(Kernel kernel, XmlClassPool xmlClassPool, object target);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        protected object GetSampleValue(Kernel kernel, object target)
        {
            switch (BaseTypeUtil.GetBaseType(DataType))
            {
                case BaseType.Boolean:
                    return false;

                case BaseType.Byte:
                    return (byte)1;

                case BaseType.Char:
                    return 'a';

                case BaseType.Comb:
                    return Comb.NewComb(DateTimeUtil.EametaBirthday);

                case BaseType.DateTime:
                    return DateTimeUtil.EametaBirthday;

                case BaseType.Decimal:
                    return 1m;

                case BaseType.Double:
                    return 1d;

                case BaseType.Int16:
                    return (Int16)1;

                case BaseType.Int32:
                    return 1;

                case BaseType.Int64:
                    return 1L;

                case BaseType.Other:
                    return DataType.IsValueType ? Activator.CreateInstance(DataType) : null;

                case BaseType.SByte:
                    return (SByte)1;

                case BaseType.Single:
                    return 1f;

                case BaseType.String:
                    return "abc";

                case BaseType.UInt16:
                    return (uint)1;

                case BaseType.UInt32:
                    return 1u;

                case BaseType.UInt64:
                    return (UInt64)1;

                case BaseType.DataKey:
                    return DataKey.Empty;

                default:
                    return DataType.IsValueType ? Activator.CreateInstance(DataType) : null;
            }
        }
    }
}