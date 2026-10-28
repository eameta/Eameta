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
    /// 依据 XmlClass 元数据生成 XSD（元数据 Xml 的结构规范）。
    /// </summary>
    /// <remarks>
    /// <para>本类不持有 <see cref="Kernel"/>：内核在生成时传入（<c>Generate(kernel, rootTypes)</c>），
    /// 生成过程放在只存活于该次调用的 <see cref="XmlSchemaSession"/> 里，避免长生命周期对象持有内核。</para>
    /// <para>生成结果按「生成参数 + 环境指纹」缓存在 <see cref="Kernel.EraConfigCache"/>：相同内核、相同类型集合下的
    /// 重复生成直接命中缓存；插件增删类型、类型标识或平台版本变化都会换键（旧键由缓存自身的过期清理回收）。</para>
    /// <para>表达力边界（XSD 1.0 的限制，.NET 的 XmlSchemaSet 只支持 1.0）：条件出现（<c>XmlIgnoreValue</c>、
    /// 动态忽略）、值域之外的语义约束无法强制校验，只能写进 annotation；自定义序列化类型
    /// （<see cref="IXmlSerialization"/>，如 PlainDictionary、JsonNode）按宽松内容生成。</para>
    /// </remarks>
    public sealed class XmlSchemaGenerator
    {
        private readonly XmlSchemaMode mode;
        private readonly bool includeAnnotation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mode">生成模式。</param>
        public XmlSchemaGenerator(XmlSchemaMode mode)
            : this(mode, true)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mode">生成模式。</param>
        /// <param name="includeAnnotation">是否输出中文说明（title/description 性质的 annotation）</param>
        public XmlSchemaGenerator(XmlSchemaMode mode, bool includeAnnotation)
        {
            this.mode = mode;
            this.includeAnnotation = includeAnnotation;
        }

        /// <summary>
        /// 是否输出说明
        /// </summary>
        public bool IncludeAnnotation
        {
            get { return includeAnnotation; }
        }

        /// <summary>
        /// 
        /// </summary>
        public XmlSchemaMode Mode
        {
            get { return mode; }
        }

        #region 静态入口

        /// <summary>
        /// 为单个元模型类型生成 XSD（含其可达类型闭包）。
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <param name="rootType">根类型（如 typeof(Entity)）。</param>
        /// <param name="mode">生成模式。</param>
        /// <returns>XSD 文本。</returns>
        public static string Generate(Kernel kernel, Type rootType, XmlSchemaMode mode)
        {
            ArgumentValidation.CheckNull(nameof(rootType), rootType);

            return new XmlSchemaGenerator(mode).Generate(kernel, new Type[] { rootType });
        }

        /// <summary>
        /// 为单个元模型类型生成 XSD（宽松模式）。
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <param name="rootType">根类型。</param>
        /// <returns>XSD 文本。</returns>
        public static string Generate(Kernel kernel, Type rootType)
        {
            return Generate(kernel, rootType, XmlSchemaMode.Loose);
        }

        /// <summary>
        /// 为全部可序列化类型生成 XSD。
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <param name="mode">生成模式。</param>
        /// <returns>XSD 文本。</returns>
        public static string GenerateAll(Kernel kernel, XmlSchemaMode mode)
        {
            return GenerateAll(kernel, mode, true);
        }

        /// <summary>
        /// 为全部可序列化类型生成 XSD。
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <param name="mode">生成模式。</param>
        /// <param name="includeAnnotation">是否输出中文说明（title/description 性质的 annotation）</param>
        /// <returns>XSD 文本。</returns>
        public static string GenerateAll(Kernel kernel, XmlSchemaMode mode, bool includeAnnotation)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            return new XmlSchemaGenerator(mode, includeAnnotation).Generate(kernel, GetAllRootTypes(kernel));
        }

        /// <summary>
        /// 为全部可序列化类型生成 XSD（宽松模式）。
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <returns>XSD 文本。</returns>
        public static string GenerateAll(Kernel kernel)
        {
            return GenerateAll(kernel, XmlSchemaMode.Loose);
        }

        #endregion

        #region 生成

        /// <summary>
        /// 为指定根类型集合生成 XSD（命中缓存时直接返回缓存内容）。
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <param name="rootTypes">根类型集合。</param>
        /// <returns>XSD 文本。</returns>
        public string Generate(Kernel kernel, IEnumerable<Type> rootTypes)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(rootTypes), rootTypes);

            List<Type> roots = Normalize(rootTypes);

            string cached;
            if (XmlSchemaCache.TryGet(kernel, mode, includeAnnotation, roots, out cached))
            {
                return cached;
            }

            string xsd = new XmlSchemaSession(kernel, mode, includeAnnotation).Generate(roots);
            XmlSchemaCache.Save(kernel, mode, includeAnnotation, roots, xsd);
            return xsd;
        }

        /// <summary>
        /// 为全部可 Xml 序列化类型生成 XSD。
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <returns>XSD 文本。</returns>
        public string GenerateAllTypes(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            return Generate(kernel, GetAllRootTypes(kernel));
        }

        #endregion

        /// <summary>
        /// 取全部可 Xml 序列化类型（作为根类型集合）
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <returns>根类型集合。</returns>
        private static List<Type> GetAllRootTypes(Kernel kernel)
        {
            List<Type> roots = new List<Type>();
            foreach (XmlClass xmlClass in XmlClass.GetPool(kernel).GetAll())
            {
                roots.Add(xmlClass.Type);
            }

            return roots;
        }

        /// <summary>
        /// 规范化根类型集合（去空、去重、按全名排序，保证缓存键与输出顺序确定）
        /// </summary>
        /// <param name="rootTypes"></param>
        /// <returns></returns>
        private static List<Type> Normalize(IEnumerable<Type> rootTypes)
        {
            List<Type> roots = new List<Type>();
            foreach (Type type in rootTypes)
            {
                if (type != null && !roots.Contains(type))
                {
                    roots.Add(type);
                }
            }

            roots.Sort(delegate (Type type1, Type type2) { return String.CompareOrdinal(type1.FullName, type2.FullName); });
            return roots;
        }
    }
}
