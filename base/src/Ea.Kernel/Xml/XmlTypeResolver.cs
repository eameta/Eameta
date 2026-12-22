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

namespace Ea.Xml
{
    /// <summary>
    /// Xml反序列化时的类型解析辅助
    /// <para>统一解析顺序：有效且落在候选范围内的 type-id → 元素名在候选范围内唯一匹配；调用方再决定是否使用兜底类型。</para>
    /// </summary>
    internal static class XmlTypeResolver
    {
        /// <summary>
        /// 在候选基类范围内解析类型
        /// </summary>
        /// <param name="classPool"></param>
        /// <param name="typeIdString">Xml节点上的 type-id，可为空</param>
        /// <param name="elementName">Xml元素名，可为空</param>
        /// <param name="baseType">候选基类；为 null 时不限制范围</param>
        /// <param name="allowDerived">是否允许候选基类的派生类型</param>
        /// <param name="xmlClass"></param>
        /// <returns></returns>
        internal static bool TryResolve(XmlClassPool classPool, string typeIdString, string elementName, Type baseType, bool allowDerived, out XmlClass xmlClass)
        {
            ArgumentValidation.CheckNull(nameof(classPool), classPool);

            XmlClass byTypeId;
            if (TryGetByTypeId(classPool, typeIdString, out byTypeId) && IsInRange(byTypeId.Type, baseType, allowDerived))
            {
                xmlClass = byTypeId;
                return true;
            }

            if (!String.IsNullOrEmpty(elementName))
            {
                XmlClass byName;
                if (classPool.TryGetByName(elementName, baseType, out byName) && IsInRange(byName.Type, baseType, allowDerived))
                {
                    xmlClass = byName;
                    return true;
                }
            }

            xmlClass = null;
            return false;
        }

        /// <summary>
        /// 在候选类型集合内解析类型
        /// </summary>
        /// <param name="classPool"></param>
        /// <param name="typeIdString">Xml节点上的 type-id，可为空</param>
        /// <param name="elementName">Xml元素名，可为空</param>
        /// <param name="candidateTypes">候选类型集合</param>
        /// <param name="xmlClass"></param>
        /// <returns></returns>
        internal static bool TryResolve(XmlClassPool classPool, string typeIdString, string elementName, ICollection<Type> candidateTypes, out XmlClass xmlClass)
        {
            ArgumentValidation.CheckNull(nameof(classPool), classPool);
            ArgumentValidation.CheckNull(nameof(candidateTypes), candidateTypes);

            HashSet<Type> candidates = new HashSet<Type>(candidateTypes);

            XmlClass byTypeId;
            if (TryGetByTypeId(classPool, typeIdString, out byTypeId) && candidates.Contains(byTypeId.Type))
            {
                xmlClass = byTypeId;
                return true;
            }

            if (!String.IsNullOrEmpty(elementName))
            {
                XmlClass match = null;
                foreach (Type type in candidates)
                {
                    if (type.Name != elementName && type.FullName != elementName)
                    {
                        continue;
                    }

                    XmlClass candidate;
                    if (!classPool.TryGet(type, out candidate))
                    {
                        continue;
                    }

                    if (match != null)
                    {
                        // 候选集合内仍有多个同名类型，不猜测
                        xmlClass = null;
                        return false;
                    }
                    match = candidate;
                }

                if (match != null)
                {
                    xmlClass = match;
                    return true;
                }
            }

            xmlClass = null;
            return false;
        }

        /// <summary>
        /// 按 type-id 查找已注册的类型
        /// </summary>
        /// <param name="classPool"></param>
        /// <param name="typeIdString"></param>
        /// <param name="xmlClass"></param>
        /// <returns></returns>
        internal static bool TryGetByTypeId(XmlClassPool classPool, string typeIdString, out XmlClass xmlClass)
        {
            xmlClass = null;
            if (String.IsNullOrEmpty(typeIdString))
            {
                return false;
            }

            Comb typeId;
            try
            {
                typeId = Plain.DeserializeComb(typeIdString);
            }
            catch (Exception)
            {
                // 格式非法按“找不到”处理，交由名称回退
                return false;
            }

            return classPool.TryGet(typeId, out xmlClass);
        }

        /// <summary>
        /// 判断类型是否落在候选范围内
        /// </summary>
        /// <param name="type"></param>
        /// <param name="baseType"></param>
        /// <param name="allowDerived"></param>
        /// <returns></returns>
        private static bool IsInRange(Type type, Type baseType, bool allowDerived)
        {
            if (baseType == null)
            {
                return true;
            }

            return allowDerived ? baseType.IsAssignableFrom(type) : type == baseType;
        }
    }
}
