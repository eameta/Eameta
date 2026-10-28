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
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 实体字段（EntityField）的 XSD 说明提供者：补充需要运行时推导的字段语义。
    /// </summary>
    /// <remarks>
    /// <para>静态说明文字统一由 <see cref="ResourceSchemaAnnotationProvider"/> 按资源项输出
    /// （类型级 <c>TypeRes_Ea_Data_EntityField_Schema</c>，属性级 <c>Property_Ea_Data_EntityField_{属性名}_Schema</c>，
    /// 中英文分别见 <c>Properties\Resources.resx</c> 与 <c>Properties\Resources.en.resx</c>）。</para>
    /// <para>这里只负责 <c>DataType</c> 一条：本站点可用的数据类型清单要靠反射现场枚举，
    /// 对应资源项 <c>Property_Ea_Data_EntityField_DataType_Schema</c> 含 <c>{0}</c> 占位符，
    /// 通用提供者遇到占位符会跳过，由这里填充。</para>
    /// </remarks>
    public sealed class EntityFieldSchemaAnnotationProvider : IXmlSchemaAnnotationProvider
    {
        private static readonly Type DataTypeType = typeof(DataType);

        /// <summary>
        /// 类型级说明全部来自资源（通用提供者输出），这里不追加
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClass"></param>
        /// <param name="lines"></param>
        void IXmlSchemaAnnotationProvider.AnnotateType(Kernel kernel, XmlClass xmlClass, IList<string> lines)
        {
        }

        /// <summary>
        /// 追加需要运行时推导的属性级说明（当前只有 DataType 的可用类型清单）
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClass"></param>
        /// <param name="property"></param>
        /// <param name="lines"></param>
        void IXmlSchemaAnnotationProvider.AnnotateProperty(Kernel kernel, XmlClass xmlClass, XmlProperty property, IList<string> lines)
        {
            if (kernel == null || xmlClass == null || xmlClass.Type != typeof(EntityField) || property == null || lines == null)
            {
                return;
            }

            if (property.Name != nameof(EntityField.DataType))
            {
                return;
            }

            // 资源文本自带 {0} 占位符，这里填本站点实际可用的数据类型清单
            string format = kernel.Resource.GetPropertyRes(typeof(EntityField),
                                                          nameof(EntityField.DataType),
                                                          ResourceSchemaAnnotationProvider.RES_NAME_SCHEMA);
            if (String.IsNullOrEmpty(format))
            {
                return;
            }

            lines.Add(Formatter.String(format, GetDataTypeCandidates(kernel)));
        }

        /// <summary>
        /// 取 DataType 的具体类型清单（短名，供提示字段类型取值域）
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private static string GetDataTypeCandidates(Kernel kernel)
        {
            List<string> names = new List<string>();
            foreach (Type type in GetLoadedTypes())
            {
                if (type != DataTypeType && !type.IsAbstract && DataTypeType.IsAssignableFrom(type))
                {
                    names.Add(type.Name);
                }
            }

            names.Sort(StringComparer.Ordinal);
            return names.Count == 0 ? "（未发现具体类型）" : String.Join("、", names.ToArray());
        }

        /// <summary>
        /// 取当前已加载程序集中的全部类型（DataType 的具体类型不一定带 Guid 特性，故不用扩展表达式筛选）
        /// </summary>
        /// <returns></returns>
        private static List<Type> GetLoadedTypes()
        {
            List<Type> types = new List<Type>();
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] assemblyTypes;
                try
                {
                    assemblyTypes = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException ex)
                {
                    assemblyTypes = ex.Types;
                }
                catch (Exception)
                {
                    continue;
                }

                foreach (Type type in assemblyTypes)
                {
                    if (type != null)
                    {
                        types.Add(type);
                    }
                }
            }

            return types;
        }
    }
}
