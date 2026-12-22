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
using Ea.Json;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Properties;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class XmlClassPool
    {
        private readonly Dictionary<Type, XmlClass> dictionary = new Dictionary<Type, XmlClass>();
        private readonly Dictionary<Comb, XmlClass> typeIdDictionary = new Dictionary<Comb, XmlClass>();
        private readonly Dictionary<string, List<XmlClass>> shortNameDictionary = new Dictionary<string, List<XmlClass>>(StringComparer.Ordinal);
        private readonly Dictionary<string, XmlClass> fullNameDictionary = new Dictionary<string, XmlClass>(StringComparer.Ordinal);
        private readonly HashSet<string> ambiguousShortNames = new HashSet<string>(StringComparer.Ordinal);
        private readonly Dictionary<Type, IJsonDeserializingTypeDetector> jsonDeserializingTypeDetectors = new Dictionary<Type, IJsonDeserializingTypeDetector>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal XmlClassPool(Kernel kernel)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif
            Expression expression = ExtensionExpression.AttributeSimpleClass(XmlClass.XmlSerializableAttributeType, false);
            foreach (Type type in kernel.Extension.Get(expression).Types)
            {
                try
                {
                    XmlClass xmlClass = new XmlClass(kernel, type);
                    dictionary.Add(xmlClass.Type, xmlClass);
                    typeIdDictionary.Add(xmlClass.Id, xmlClass);
                    AddNameIndex(xmlClass);
                }
                catch (Exception ex)
                {
                    throw new CodeException(string.Format("Fail to register XmlClass \"{0}\".", type), ex);
                }
            }

            // IJsonDeserializingTypeDetector
            Expression jsonDeserializingTypeDetectorCondition = Expression.And(new TypeIsClassExpression(),
                                              new TypeIsAbstractExpression(),
                                              new TypeAttributeExpression(typeof(JsonDeserializingTypeDetectorAttribute), false));
            foreach (Type type in kernel.Extension.Get(jsonDeserializingTypeDetectorCondition).Types)
            {
                JsonDeserializingTypeDetectorAttribute attr = (JsonDeserializingTypeDetectorAttribute)type.GetCustomAttribute(typeof(JsonDeserializingTypeDetectorAttribute));
                IJsonDeserializingTypeDetector typeDetector = kernel.CreateInstance<IJsonDeserializingTypeDetector>(attr.TypeDetector);
                try
                {
                    jsonDeserializingTypeDetectors.Add(type, typeDetector);
                }
                catch (Exception ex)
                {
                    throw new CodeException(string.Format("Fail to register IJsonDeserializingTypeDetector \"{0}\".", type), ex);
                }
            }
        }

        /// <summary>
        /// 注册类型名称索引（短名允许多个同名类型，匹配时按候选范围过滤；全名应唯一）
        /// </summary>
        /// <param name="xmlClass"></param>
        private void AddNameIndex(XmlClass xmlClass)
        {
            string shortName = xmlClass.Type.Name;
            List<XmlClass> list;
            if (!shortNameDictionary.TryGetValue(shortName, out list))
            {
                list = new List<XmlClass>(1);
                shortNameDictionary.Add(shortName, list);
            }
            list.Add(xmlClass);
            if (list.Count > 1)
            {
                // 同名多类型：短名本身有歧义，只能靠候选范围进一步筛选
                ambiguousShortNames.Add(shortName);
            }

            string fullName = xmlClass.Type.FullName;
            if (fullName != null && !fullNameDictionary.ContainsKey(fullName))
            {
                fullNameDictionary.Add(fullName, xmlClass);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool Contains(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return dictionary.ContainsKey(type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool ContainsInternal(Type type)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
#endif
            return dictionary.ContainsKey(type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="xmlClass"></param>
        /// <returns></returns>
        public bool TryGet(Type type, out XmlClass xmlClass)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return dictionary.TryGetValue(type, out xmlClass);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public XmlClass Get(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            try
            {
                return dictionary[type];
            }
            catch (KeyNotFoundException ex)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Xml_XmlClassPool_NotFoundByType, type), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public XmlClass Get(Comb typeId)
        {
            ArgumentValidation.CheckEmpty(nameof(typeId), typeId);
            try
            {
                return typeIdDictionary[typeId];
            }
            catch (KeyNotFoundException ex)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Xml_XmlClassPool_NotFoundByTypeId, typeId), ex);
            }
        }

        /// <summary>
        /// 按类型标识查找已注册的Xml类
        /// </summary>
        /// <param name="typeId"></param>
        /// <param name="xmlClass"></param>
        /// <returns></returns>
        internal bool TryGet(Comb typeId, out XmlClass xmlClass)
        {
            return typeIdDictionary.TryGetValue(typeId, out xmlClass);
        }

        /// <summary>
        /// 按类型名称查找已注册的Xml类
        /// <para>名称按类型全名或短名匹配；短名存在多个同名类型时视为歧义，返回 false。</para>
        /// </summary>
        /// <param name="name">类型全名或短名</param>
        /// <param name="xmlClass"></param>
        /// <returns></returns>
        internal bool TryGetByName(string name, out XmlClass xmlClass)
        {
            return TryGetByName(name, null, out xmlClass);
        }

        /// <summary>
        /// 在指定候选范围内按类型名称查找已注册的Xml类
        /// <para>名称按类型全名或短名匹配；匹配结果必须落在 <paramref name="baseType"/> 的派生/实现类型内且唯一。</para>
        /// </summary>
        /// <param name="name">类型全名或短名</param>
        /// <param name="baseType">候选基类；为 null 时不做范围限制</param>
        /// <param name="xmlClass"></param>
        /// <returns></returns>
        internal bool TryGetByName(string name, Type baseType, out XmlClass xmlClass)
        {
            xmlClass = null;
            if (String.IsNullOrEmpty(name))
            {
                return false;
            }

            XmlClass fullNameMatch;
            if (fullNameDictionary.TryGetValue(name, out fullNameMatch) && IsInRange(fullNameMatch, baseType))
            {
                xmlClass = fullNameMatch;
                return true;
            }

            List<XmlClass> list;
            if (!shortNameDictionary.TryGetValue(name, out list))
            {
                return false;
            }

            // 无范围限制时，同名多类型无法唯一确定，直接视为歧义
            if (baseType == null && ambiguousShortNames.Contains(name))
            {
                return false;
            }

            XmlClass match = null;
            foreach (XmlClass item in list)
            {
                if (!IsInRange(item, baseType))
                {
                    continue;
                }

                if (match != null)
                {
                    // 范围内仍有多个同名类型，不猜测
                    return false;
                }
                match = item;
            }

            xmlClass = match;
            return match != null;
        }

        /// <summary>
        /// 判断类型是否落在候选范围内
        /// </summary>
        /// <param name="xmlClass"></param>
        /// <param name="baseType"></param>
        /// <returns></returns>
        private static bool IsInRange(XmlClass xmlClass, Type baseType)
        {
            return baseType == null || baseType.IsAssignableFrom(xmlClass.Type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<XmlClass> GetAll()
        {
            return dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="declearType"></param>
        /// <param name="detector"></param>
        /// <returns></returns>
        public bool TryGetJsonDeserializingTypeDetector(Type declearType, out IJsonDeserializingTypeDetector detector)
        {
            ArgumentValidation.CheckNull(nameof(declearType), declearType);
            return jsonDeserializingTypeDetectors.TryGetValue(declearType, out detector);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static XmlClassPool CreatePool(Kernel kernel)
        {
            return new XmlClassPool(kernel);
        }
    }
}