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
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using Ea.Expressive;
using Ea.Extensive;

namespace Ea.Xml
{
    /// <summary>
    /// 单次 XSD 生成会话：在调用期内持有 <see cref="Kernel"/> 与生成过程状态，调用结束即释放。
    /// </summary>
    /// <remarks>
    /// <para>对外的入口是 <see cref="XmlSchemaGenerator"/>（不持有 Kernel）；本类由其在单次生成内创建，
    /// 不应被缓存或跨调用复用（收集与命名状态是每实例一份）。</para>
    /// <para>数据来源全部是运行时既有的序列化元数据：<see cref="XmlClassPool.GetAll"/>（全部带
    /// <see cref="XmlSerializableAttribute"/> 的类型）、<see cref="XmlClass.Properties"/>（已经过静态条件裁剪的属性集合）、
    /// <see cref="XmlClass.Id"/>（type-id）。因此生成结果与平台实际序列化行为同源，不需要额外维护一份描述。</para>
    /// <para>表达力边界（XSD 1.0 的限制，.NET 的 XmlSchemaSet 只支持 1.0）：条件出现（<c>XmlIgnoreValue</c>、
    /// 动态忽略）、值域之外的语义约束无法强制校验，只能写进 annotation；自定义序列化类型
    /// （<see cref="IXmlSerialization"/>，如 PlainDictionary、JsonNode）按宽松内容生成。</para>
    /// </remarks>
    internal sealed class XmlSchemaSession
    {
        private const string XSD_NAMESPACE = "http://www.w3.org/2001/XMLSchema";
        private const string XSD_PREFIX = "xs";
        private const string INDENT_CHARS = "    ";
        private const string INDENT = "    ";

        /// <summary>
        /// 逗号分隔值（CsvUtil）字面量类型名
        /// </summary>
        private const string CSV_LITERAL = "CsvLiteral";

        private static readonly Type XmlSerializationType = typeof(IXmlSerialization);

        private readonly Kernel kernel;
        private readonly XmlClassPool classPool;
        private readonly XmlSchemaMode mode;
        private readonly bool includeAnnotation;
        private readonly IList<IXmlSchemaAnnotationProvider> annotationProviders;

        // 可达类型闭包
        private readonly List<Type> collectedTypes = new List<Type>();
        private readonly HashSet<Type> collectedSet = new HashSet<Type>();
        private readonly Dictionary<Type, XmlClass> collectedClasses = new Dictionary<Type, XmlClass>();

        // 命名
        private readonly Dictionary<Type, string> typeNames = new Dictionary<Type, string>();
        private readonly HashSet<string> usedTypeNames = new HashSet<string>(StringComparer.Ordinal);
        private readonly Dictionary<Type, string> elementNames = new Dictionary<Type, string>();
        private readonly HashSet<Type> wellKnownEnumTypes = new HashSet<Type>();
        private readonly Dictionary<Type, string> enumTypeNames = new Dictionary<Type, string>();
        private readonly HashSet<string> usedEnumTypeNames = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>
        /// 创建生成会话。
        /// </summary>
        /// <param name="kernel">内核（仅在本次生成期间持有）。</param>
        /// <param name="mode">生成模式。</param>
        /// <param name="includeAnnotation">是否输出中文说明（title/description 性质的 annotation）。</param>
        internal XmlSchemaSession(Kernel kernel, XmlSchemaMode mode, bool includeAnnotation)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            this.kernel = kernel;
            this.mode = mode;
            this.includeAnnotation = includeAnnotation;
            classPool = XmlClass.GetPool(kernel);

            List<IXmlSchemaAnnotationProvider> providers = new List<IXmlSchemaAnnotationProvider>();
            Expression condition = ExtensionExpression.ConcreteClass(typeof(IXmlSchemaAnnotationProvider));
            foreach (Type type in kernel.Extension.Get(condition).Types)
            {
                try
                {
                    providers.Add((IXmlSchemaAnnotationProvider)kernel.CreateInstance(type));
                }
                catch (Exception ex)
                {
                    throw new XmlException(String.Format("创建 XSD 说明提供者 {0} 失败。", type.FullName), ex);
                }
            }
            annotationProviders = providers.AsReadOnly();
        }

        #region 生成

        /// <summary>
        /// 为指定根类型集合生成 XSD。
        /// </summary>
        /// <param name="rootTypes">根类型集合。</param>
        /// <returns>XSD 文本。</returns>
        public string Generate(IEnumerable<Type> rootTypes)
        {
            ArgumentValidation.CheckNull(nameof(rootTypes), rootTypes);

            List<Type> roots = new List<Type>();
            foreach (Type rootType in rootTypes)
            {
                if (rootType == null || roots.Contains(rootType))
                {
                    continue;
                }
                if (!classPool.Contains(rootType))
                {
                    throw new XmlException(String.Format("类型 {0} 未注册为可 Xml 序列化类型（缺少 XmlSerializableAttribute）。", rootType.FullName));
                }
                roots.Add(rootType);
                Collect(rootType);
            }

            if (collectedTypes.Count == 0)
            {
                throw new XmlException("没有可生成 XSD 的类型。");
            }

            PrepareNames();

            EncodingStringWriter stringWriter = new EncodingStringWriter(Encoding.UTF8);
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.IndentChars = INDENT_CHARS;
            settings.Encoding = Encoding.UTF8;
            settings.OmitXmlDeclaration = false;
            using (XmlWriter writer = XmlWriter.Create(stringWriter, settings))
            {
                WriteSchema(writer, roots);
                writer.Flush();
            }

            return stringWriter.ToString();
        }

        /// <summary>
        /// 收集类型可达闭包
        /// </summary>
        /// <param name="type"></param>
        private void Collect(Type type)
        {
            if (type == null || collectedSet.Contains(type))
            {
                return;
            }

            XmlClass xmlClass;
            if (!classPool.TryGet(type, out xmlClass))
            {
                // 非 [XmlSerializable] 类型（简单类型等），无需生成 complexType
                return;
            }

            collectedSet.Add(type);
            collectedTypes.Add(type);
            collectedClasses.Add(type, xmlClass);

            foreach (Type referencedType in GetReferencedTypes(xmlClass))
            {
                Collect(referencedType);
            }
        }

        /// <summary>
        /// 求某类型直接引用的复杂类型（复杂属性与集合属性的成员类型）
        /// </summary>
        /// <param name="xmlClass"></param>
        /// <returns></returns>
        private IEnumerable<Type> GetReferencedTypes(XmlClass xmlClass)
        {
            IEnumerator<XmlProperty> elementEnumerator = xmlClass.Properties.GetElementEnumerator();
            elementEnumerator.Reset();
            while (elementEnumerator.MoveNext())
            {
                XmlProperty property = elementEnumerator.Current;
                if (property == null)
                {
                    continue;
                }

                if (property is XmlComplexProperty)
                {
                    foreach (Type candidate in GetComplexCandidates(property))
                    {
                        yield return candidate;
                    }
                }
                else if (property is XmlArrayProperty)
                {
                    XmlArrayProperty arrayProperty = (XmlArrayProperty)property;
                    foreach (Type candidate in GetItemCandidates(arrayProperty.ItemType, arrayProperty.ItemTypes))
                    {
                        yield return candidate;
                    }
                }
            }

            IEnumerator<XmlEnumerableProperty> enumerableEnumerator = xmlClass.Properties.GetEnumerableEnumerator();
            enumerableEnumerator.Reset();
            while (enumerableEnumerator.MoveNext())
            {
                XmlEnumerableProperty property = enumerableEnumerator.Current;
                if (property == null)
                {
                    continue;
                }

                foreach (Type candidate in GetItemCandidates(property.ItemType, property.ItemTypes))
                {
                    yield return candidate;
                }
            }
        }

        /// <summary>
        /// 求复杂属性的候选类型集合（属性声明类型的可赋值具体类型，优先声明类型自身）
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        private IList<Type> GetComplexCandidates(XmlProperty property)
        {
            List<Type> candidates = new List<Type>();
            Type dataType = property.DataType;

            if (dataType != null && !dataType.IsAbstract && !dataType.IsInterface && classPool.Contains(dataType)
                && !XmlSerializationType.IsAssignableFrom(dataType))
            {
                candidates.Add(dataType);
            }

            if (dataType != null)
            {
                Expression expression = ExtensionExpression.AttributeSimpleClass(dataType, Util.GuidAttributeType, false);
                foreach (Type type in kernel.Extension.Get(expression).Types)
                {
                    if (!candidates.Contains(type) && classPool.Contains(type) && !XmlSerializationType.IsAssignableFrom(type))
                    {
                        candidates.Add(type);
                    }
                }
            }

            return candidates;
        }

        /// <summary>
        /// 求集合成员候选类型
        /// </summary>
        /// <param name="itemType"></param>
        /// <param name="itemTypes"></param>
        /// <returns></returns>
        private static IEnumerable<Type> GetItemCandidates(Type itemType, XmlEnumerableTypeCollection itemTypes)
        {
            if (itemType != null)
            {
                yield return itemType;
                yield break;
            }

            if (itemTypes == null)
            {
                yield break;
            }

            foreach (Type type in itemTypes)
            {
                yield return type;
            }
        }

        /// <summary>
        /// 分配类型名与元素名
        /// </summary>
        private void PrepareNames()
        {
            // 元素名：短名唯一时用短名，冲突（同名不同命名空间）时退回全名，与 XmlEnumerableTypeCollection 的口径一致
            Dictionary<string, int> shortNameCount = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (Type type in collectedTypes)
            {
                string shortName = type.Name;
                int count;
                shortNameCount.TryGetValue(shortName, out count);
                shortNameCount[shortName] = count + 1;
            }

            foreach (Type type in collectedTypes)
            {
                RegisterTypeName(type);
                elementNames[type] = shortNameCount[type.Name] == 1 ? type.Name : SanitizeIdentifier(type.FullName);
            }

            // 枚举 simpleType 必须在写 complexType 之前全部注册（属性引用它们）
            CollectEnumTypes();
        }

        /// <summary>
        /// 注册属性涉及的全部枚举类型
        /// </summary>
        private void CollectEnumTypes()
        {
            foreach (Type type in collectedTypes)
            {
                XmlClass xmlClass = collectedClasses[type];

                IEnumerator<XmlProperty> plainEnumerator = xmlClass.Properties.GetPlainEnumerator();
                plainEnumerator.Reset();
                while (plainEnumerator.MoveNext())
                {
                    RegisterEnumTypeOfProperty(plainEnumerator.Current);
                }

                IEnumerator<XmlProperty> elementEnumerator = xmlClass.Properties.GetElementEnumerator();
                elementEnumerator.Reset();
                while (elementEnumerator.MoveNext())
                {
                    RegisterEnumTypeOfProperty(elementEnumerator.Current);
                }

                IEnumerator<XmlEnumerableProperty> enumerableEnumerator = xmlClass.Properties.GetEnumerableEnumerator();
                enumerableEnumerator.Reset();
                while (enumerableEnumerator.MoveNext())
                {
                    XmlEnumerableProperty property = enumerableEnumerator.Current;
                    if (property == null)
                    {
                        continue;
                    }

                    RegisterEnumType(property.ItemType);
                    if (property.ItemTypes != null)
                    {
                        foreach (Type itemType in property.ItemTypes)
                        {
                            RegisterEnumType(itemType);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 注册属性数据类型的枚举
        /// </summary>
        /// <param name="property"></param>
        private void RegisterEnumTypeOfProperty(XmlProperty property)
        {
            if (property == null)
            {
                return;
            }

            Type dataType = property.DataType;
            if (dataType != null)
            {
                RegisterEnumType(dataType.IsArray ? dataType.GetElementType() : dataType);
            }

            XmlArrayProperty arrayProperty = property as XmlArrayProperty;
            if (arrayProperty != null)
            {
                RegisterEnumType(arrayProperty.ItemType);
                if (arrayProperty.ItemTypes != null)
                {
                    foreach (Type itemType in arrayProperty.ItemTypes)
                    {
                        RegisterEnumType(itemType);
                    }
                }
            }
        }

        /// <summary>
        /// 注册枚举类型（非枚举时忽略）
        /// </summary>
        /// <param name="type"></param>
        private void RegisterEnumType(Type type)
        {
            if (type != null && type.IsEnum)
            {
                RegisterEnumTypeName(type);
            }
        }

        /// <summary>
        /// 注册类型名（保证 XSD 内唯一）
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private string RegisterTypeName(Type type)
        {
            string name;
            if (typeNames.TryGetValue(type, out name))
            {
                return name;
            }

            string baseName = SanitizeIdentifier(type.FullName);
            name = baseName;
            int index = 2;
            while (!usedTypeNames.Add(name))
            {
                name = baseName + "_" + index.ToString(System.Globalization.CultureInfo.InvariantCulture);
                index++;
            }

            typeNames[type] = name;
            return name;
        }

        /// <summary>
        /// 注册枚举类型名（按枚举类型唯一）
        /// </summary>
        /// <param name="enumType"></param>
        /// <returns></returns>
        private string RegisterEnumTypeName(Type enumType)
        {
            string name;
            if (enumTypeNames.TryGetValue(enumType, out name))
            {
                return name;
            }

            string baseName = "Enum_" + SanitizeIdentifier(enumType.FullName);
            name = baseName;
            int index = 2;
            while (!usedEnumTypeNames.Add(name))
            {
                name = baseName + "_" + index.ToString(System.Globalization.CultureInfo.InvariantCulture);
                index++;
            }

            wellKnownEnumTypes.Add(enumType);
            enumTypeNames[enumType] = name;
            return name;
        }

        /// <summary>
        /// 把类型全名清洗成合法且稳定的 XSD 标识符
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private static string SanitizeIdentifier(string name)
        {
            StringBuilder builder = new StringBuilder(name.Length + 1);
            foreach (char chr in name)
            {
                if ((chr >= '0' && chr <= '9') || (chr >= 'a' && chr <= 'z') || (chr >= 'A' && chr <= 'Z')
                    || chr == '_' || chr == '-' || chr == '.')
                {
                    builder.Append(chr);
                }
                else
                {
                    builder.Append('_');
                }
            }

            if (builder.Length == 0)
            {
                return "_";
            }

            char first = builder[0];
            if ((first >= '0' && first <= '9') || first == '-' || first == '.')
            {
                builder.Insert(0, '_');
            }

            return builder.ToString();
        }

        #endregion

        #region 写 XSD

        /// <summary>
        /// 写整份 schema
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="roots"></param>
        private void WriteSchema(XmlWriter writer, IList<Type> roots)
        {
            writer.WriteStartDocument();
            writer.WriteComment(String.Format(" Eameta 元数据 Xml 规范（模式：{0}，类型数：{1}） ", mode, collectedTypes.Count));
            writer.WriteStartElement(XSD_PREFIX, "schema", XSD_NAMESPACE);

            if (includeAnnotation)
            {
                WriteAnnotation(writer, BuildSchemaAnnotation());
            }

            WriteLiteralTypes(writer);
            WriteEnumTypes(writer);

            // 根元素声明
            foreach (Type root in roots)
            {
                XmlClass xmlClass;
                if (!collectedClasses.TryGetValue(root, out xmlClass))
                {
                    continue;
                }

                List<string> lines = includeAnnotation ? BuildTypeAnnotation(xmlClass) : new List<string>();
                if (includeAnnotation)
                {
                    lines.Insert(0, String.Format("根元素：{0}（{1}）", elementNames[root], root.FullName));
                }
                writer.WriteStartElement(XSD_PREFIX, "element", XSD_NAMESPACE);
                writer.WriteAttributeString("name", elementNames[root]);
                writer.WriteAttributeString("type", typeNames[root]);
                WriteAnnotation(writer, lines);
                writer.WriteEndElement();
            }

            // 各类型的 complexType
            List<Type> ordered = new List<Type>(collectedTypes);
            ordered.Sort(delegate (Type type1, Type type2)
                             {
                                 return String.CompareOrdinal(typeNames[type1], typeNames[type2]);
                             });

            foreach (Type type in ordered)
            {
                WriteComplexType(writer, collectedClasses[type]);
            }

            writer.WriteEndElement();
            writer.WriteEndDocument();
        }

        /// <summary>
        /// schema 级说明
        /// </summary>
        /// <returns></returns>
        private IList<string> BuildSchemaAnnotation()
        {
            List<string> lines = new List<string>();
            lines.Add("Eameta 元数据 Xml 规范，由平台序列化元数据（XmlClass）自动生成，请勿手工维护。");
            if (mode == XmlSchemaMode.Strict)
            {
                lines.Add("严格模式：元素顺序与平台输出一致（先元素属性、后集合属性，各自按名排序），type-id 限定为本站点已注册的类型标识。");
                lines.Add("平台反序列化对未知节点是宽容的（跳过），因此本模式校验更严，用于校验新生成/导入的元数据。");
            }
            else
            {
                lines.Add("宽松模式：元素顺序自由，type-id 用 32 位 16 进制格式约束，用于生成元数据（供 AI 编程工具参照）。");
                lines.Add("等价于平台的反序列化宽容度：只要元素名/嵌套/属性值合法即通过。");
            }

            lines.Add("所有字段都可省略（平台序列化时不写出空值、不写出等于忽略值的字段），因此 XSD 无法表达“必填”；必填与取值范围见各字段的说明。");
            lines.Add("平台还做 XSD 之外的语义校验（元数据路径匹配、初始化、唯一约束等），XSD 通过不等于平台一定能加载。");
            return lines;
        }

        /// <summary>
        /// 写字面量类型（对应 kernel.Plain 的文本格式）
        /// </summary>
        /// <param name="writer"></param>
        private void WriteLiteralTypes(XmlWriter writer)
        {
            // 布尔：Plain 输出 true/false，反序列化还接受 1/0（xs:boolean 恰好覆盖 true/false/1/0）
            WriteLiteralType(writer, "BooleanLiteral", "xs:boolean", null,
                             "布尔字面量：平台输出 true/false，也接受 1/0。");

            // Comb：32 位 16 进制
            WriteLiteralType(writer, "CombLiteral", "xs:string", "[0-9a-fA-F]{32}",
                             "Comb（16 字节标识）字面量：32 位 16 进制（无连字符），与 Guid 特性派生一致。");

            // 日期时间（Plain.Serialize 的自定义格式：日期必给，时间与秒、微秒按需输出）
            WriteLiteralType(writer, "DateTimeLiteral", "xs:string",
                             "[0-9]{4}-[0-9]{2}-[0-9]{2}( [0-9]{2}:[0-9]{2}(:[0-9]{2}(\\.[0-9]{1,6})?)?)?",
                             "日期时间字面量：yyyy-MM-dd[ HH:mm[:ss[.ffffff]]]，时间部分按需输出（零时间只给日期）。");

            WriteLiteralType(writer, "DateTimeOffsetLiteral", "xs:string",
                             "[0-9]{4}-[0-9]{2}-[0-9]{2}( [0-9]{2}:[0-9]{2}(:[0-9]{2}(\\.[0-9]{1,6})?)?)?(Z|[+-][0-9]{2}:[0-9]{2})",
                             "带时区偏移的日期时间字面量：在日期时间后附加 Z（零偏移）或 ±HH:mm。");

            WriteLiteralType(writer, "DateLiteral", "xs:string", "[0-9]{4}-[0-9]{2}-[0-9]{2}",
                             "日期字面量：yyyy-MM-dd。");

            WriteLiteralType(writer, "TimeLiteral", "xs:string", "[0-9]{2}:[0-9]{2}:[0-9]{2}",
                             "时间字面量：HH:mm:ss（固定三段）。");

            WriteLiteralType(writer, "TimeSpanLiteral", "xs:string",
                             "(-)?([0-9]+\\.)?[0-9]{2}:[0-9]{2}:[0-9]{2}(\\.[0-9]{1,7})?",
                             "时间间隔字面量：[-][d.]hh:mm:ss[.fffffff]（TimeSpan.ToString 的输出）。");

            WriteLiteralType(writer, "VersionLiteral", "xs:string", "[0-9]+(\\.[0-9]+){1,3}",
                             "版本号字面量：1 / 1.2 / 1.2.3 / 1.2.3.4。");

            WriteLiteralType(writer, "CharLiteral", "xs:string", ".{1}",
                             "单字符字面量。");

            WriteLiteralType(writer, "DecimalLiteral", "xs:decimal", null,
                             "小数字面量：平台按当前区域性输出（通常小数点分隔符为点）。");

            WriteLiteralType(writer, CSV_LITERAL, "xs:string", null,
                             "逗号分隔值：可 Plain 序列化的数组（如 string[]）整体写成一个属性值，"
                             + "以半角逗号分隔、含逗号或引号的项用半角双引号包裹、引号自身用两个引号转义（见 CsvUtil）。");
        }

        /// <summary>
        /// 写一个字面量 simpleType
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="name"></param>
        /// <param name="baseType"></param>
        /// <param name="pattern"></param>
        /// <param name="documentation"></param>
        private void WriteLiteralType(XmlWriter writer, string name, string baseType, string pattern, string documentation)
        {
            writer.WriteStartElement(XSD_PREFIX, "simpleType", XSD_NAMESPACE);
            writer.WriteAttributeString("name", name);

            if (includeAnnotation && !String.IsNullOrEmpty(documentation))
            {
                List<string> lines = new List<string>();
                lines.Add(documentation);
                WriteAnnotation(writer, lines);
            }

            writer.WriteStartElement(XSD_PREFIX, "restriction", XSD_NAMESPACE);
            writer.WriteAttributeString("base", baseType);
            if (!String.IsNullOrEmpty(pattern))
            {
                writer.WriteStartElement(XSD_PREFIX, "pattern", XSD_NAMESPACE);
                writer.WriteAttributeString("value", pattern);
                writer.WriteEndElement();
            }
            writer.WriteEndElement();

            writer.WriteEndElement();
        }

        /// <summary>
        /// 写枚举 simpleType（取值域来自 C# 枚举）
        /// </summary>
        /// <param name="writer"></param>
        private void WriteEnumTypes(XmlWriter writer)
        {
            List<Type> enumTypes = new List<Type>(wellKnownEnumTypes);
            enumTypes.Sort(delegate (Type type1, Type type2)
                               {
                                   return String.CompareOrdinal(enumTypeNames[type1], enumTypeNames[type2]);
                               });

            foreach (Type enumType in enumTypes)
            {
                writer.WriteStartElement(XSD_PREFIX, "simpleType", XSD_NAMESPACE);
                writer.WriteAttributeString("name", enumTypeNames[enumType]);

                if (includeAnnotation)
                {
                    List<string> lines = new List<string>();
                    string displayName = kernel.Resource.GetString(enumType);
                    lines.Add(String.Format("枚举字面量：{0}{1}（平台输出枚举成员名，反序列化忽略大小写）",
                                            enumType.FullName,
                                            String.IsNullOrEmpty(displayName) ? String.Empty : " 即 “" + displayName + "”"));
                    WriteAnnotation(writer, lines);
                }

                writer.WriteStartElement(XSD_PREFIX, "restriction", XSD_NAMESPACE);
                writer.WriteAttributeString("base", "xs:string");
                foreach (string enumName in Enum.GetNames(enumType))
                {
                    writer.WriteStartElement(XSD_PREFIX, "enumeration", XSD_NAMESPACE);
                    writer.WriteAttributeString("value", enumName);
                    if (includeAnnotation)
                    {
                        string enumDisplayName = GetEnumMemberDisplayName(enumType, enumName);
                        if (!String.IsNullOrEmpty(enumDisplayName))
                        {
                            List<string> lines = new List<string>();
                            lines.Add(enumDisplayName);
                            WriteAnnotation(writer, lines);
                        }
                    }
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();

                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// 取枚举成员在设计器里显示的名称（资源键形如 Enum_类型全名_成员名）
        /// </summary>
        /// <param name="enumType"></param>
        /// <param name="enumName"></param>
        /// <returns></returns>
        private string GetEnumMemberDisplayName(Type enumType, string enumName)
        {
            try
            {
                return kernel.Resource.GetPropertyString(enumType, enumName);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// 写一个 complexType
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="xmlClass"></param>
        private void WriteComplexType(XmlWriter writer, XmlClass xmlClass)
        {
            writer.WriteStartElement(XSD_PREFIX, "complexType", XSD_NAMESPACE);
            writer.WriteAttributeString("name", typeNames[xmlClass.Type]);

            if (includeAnnotation)
            {
                WriteAnnotation(writer, BuildTypeAnnotation(xmlClass));
            }

            // 元素属性（含按元素序列化的简单属性、复杂属性、数组）与集合属性
            List<XmlProperty> elementProperties = new List<XmlProperty>();
            IEnumerator<XmlProperty> elementEnumerator = xmlClass.Properties.GetElementEnumerator();
            elementEnumerator.Reset();
            while (elementEnumerator.MoveNext())
            {
                if (elementEnumerator.Current != null)
                {
                    elementProperties.Add(elementEnumerator.Current);
                }
            }

            List<XmlEnumerableProperty> enumerableProperties = new List<XmlEnumerableProperty>();
            IEnumerator<XmlEnumerableProperty> enumerableEnumerator = xmlClass.Properties.GetEnumerableEnumerator();
            enumerableEnumerator.Reset();
            while (enumerableEnumerator.MoveNext())
            {
                if (enumerableEnumerator.Current != null)
                {
                    enumerableProperties.Add(enumerableEnumerator.Current);
                }
            }

            bool hasContent = elementProperties.Count > 0 || enumerableProperties.Count > 0;
            if (hasContent)
            {
                // 严格模式：与平台输出顺序一致（元素属性、再集合属性，各自按名排序），用 sequence
                // 宽松模式：顺序与重复都不作要求，用 choice（minOccurs=0 且 maxOccurs=unbounded）
                string container = mode == XmlSchemaMode.Strict ? "sequence" : "choice";
                writer.WriteStartElement(XSD_PREFIX, container, XSD_NAMESPACE);
                if (mode != XmlSchemaMode.Strict)
                {
                    writer.WriteAttributeString("minOccurs", "0");
                    writer.WriteAttributeString("maxOccurs", "unbounded");
                }

                foreach (XmlProperty property in elementProperties)
                {
                    WriteElementProperty(writer, xmlClass, property);
                }

                foreach (XmlEnumerableProperty property in enumerableProperties)
                {
                    WriteItemContainerElement(writer, xmlClass, property, property.ItemType, property.ItemTypes);
                }

                writer.WriteEndElement();
            }

            // 简单属性（Xml attribute）
            IEnumerator<XmlProperty> plainEnumerator = xmlClass.Properties.GetPlainEnumerator();
            plainEnumerator.Reset();
            while (plainEnumerator.MoveNext())
            {
                XmlProperty property = plainEnumerator.Current;
                if (property == null)
                {
                    continue;
                }

                writer.WriteStartElement(XSD_PREFIX, "attribute", XSD_NAMESPACE);
                writer.WriteAttributeString("name", property.Name);
                writer.WriteAttributeString("type", GetPropertyTypeReference(property));
                if (includeAnnotation)
                {
                    WriteAnnotation(writer, BuildPropertyAnnotation(xmlClass, property));
                }
                writer.WriteEndElement();
            }

            // type-id：平台每个元素都写出，反序列化依赖它定位类型
            WriteTypeIdAttribute(writer, null);

            writer.WriteEndElement();
        }

        /// <summary>
        /// 写元素形式属性
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="property"></param>
        private void WriteElementProperty(XmlWriter writer, XmlClass xmlClass, XmlProperty property)
        {
            XmlElementPlainProperty elementPlain = property as XmlElementPlainProperty;
            if (elementPlain != null)
            {
                writer.WriteStartElement(XSD_PREFIX, "element", XSD_NAMESPACE);
                writer.WriteAttributeString("name", property.Name);
                // 原样片段（isRaw）可能是嵌套的 Xml/Json 内容，不做格式约束
                writer.WriteAttributeString("type", elementPlain.IsRaw ? "xs:anyType" : GetPropertyTypeReference(property));
                writer.WriteAttributeString("minOccurs", "0");
                if (includeAnnotation)
                {
                    WriteAnnotation(writer, BuildPropertyAnnotation(xmlClass, property));
                }
                writer.WriteEndElement();
                return;
            }

            XmlComplexProperty complex = property as XmlComplexProperty;
            if (complex != null)
            {
                WriteComplexElementProperty(writer, xmlClass, complex);
                return;
            }

            XmlArrayProperty array = property as XmlArrayProperty;
            if (array != null)
            {
                WriteItemContainerElement(writer, xmlClass, property, array.ItemType, array.ItemTypes);
                return;
            }

            // 兜底：按宽松内容处理
            WriteLaxElement(writer, xmlClass, property);
        }

        /// <summary>
        /// 写复杂属性元素
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="property"></param>
        private void WriteComplexElementProperty(XmlWriter writer, XmlClass xmlClass, XmlComplexProperty property)
        {
            IList<Type> candidates = GetComplexCandidates(property);

            if (candidates.Count == 0)
            {
                // 自定义序列化内容（IXmlSerialization，如 PlainDictionary/JsonNode）：结构由类型自身决定，XSD 不做静态约束
                writer.WriteStartElement(XSD_PREFIX, "element", XSD_NAMESPACE);
                writer.WriteAttributeString("name", property.Name);
                writer.WriteAttributeString("type", "xs:anyType");
                writer.WriteAttributeString("minOccurs", "0");
                if (includeAnnotation)
                {
                    List<string> lines = BuildPropertyAnnotation(xmlClass, property);
                    lines.Add("该节点为自定义序列化内容（IXmlSerialization），结构不做静态约束。");
                    WriteAnnotation(writer, lines);
                }
                writer.WriteEndElement();
                return;
            }

            if (candidates.Count == 1)
            {
                writer.WriteStartElement(XSD_PREFIX, "element", XSD_NAMESPACE);
                writer.WriteAttributeString("name", property.Name);
                writer.WriteAttributeString("type", typeNames[candidates[0]]);
                writer.WriteAttributeString("minOccurs", "0");
                if (includeAnnotation)
                {
                    WriteAnnotation(writer, BuildPropertyAnnotation(xmlClass, property));
                }
                writer.WriteEndElement();
                return;
            }

            // 多候选：type-id 精确约束（枚举候选类型标识），内容允许任意（mixed）
            writer.WriteStartElement(XSD_PREFIX, "element", XSD_NAMESPACE);
            writer.WriteAttributeString("name", property.Name);
            writer.WriteAttributeString("minOccurs", "0");
            if (includeAnnotation)
            {
                List<string> lines = BuildPropertyAnnotation(xmlClass, property);
                List<string> candidateNames = new List<string>();
                foreach (Type candidate in candidates)
                {
                    candidateNames.Add(elementNames[candidate]);
                }
                lines.Add(String.Format("该节点可为以下类型之一（由 type-id 指明）：{0}。各类型的成员元素见对应的 complexType。",
                                        String.Join("、", candidateNames.ToArray())));
                WriteAnnotation(writer, lines);
            }

            writer.WriteStartElement(XSD_PREFIX, "complexType", XSD_NAMESPACE);
            writer.WriteAttributeString("mixed", "true");
            writer.WriteStartElement(XSD_PREFIX, "sequence", XSD_NAMESPACE);
            writer.WriteStartElement(XSD_PREFIX, "any", XSD_NAMESPACE);
            writer.WriteAttributeString("processContents", "lax");
            writer.WriteAttributeString("minOccurs", "0");
            writer.WriteAttributeString("maxOccurs", "unbounded");
            writer.WriteEndElement();
            writer.WriteEndElement();
            WriteTypeIdAttribute(writer, candidates);
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        /// <summary>
        /// 写集合/数组属性（容器元素 + 成员元素）
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="property"></param>
        /// <param name="itemType"></param>
        /// <param name="itemTypes"></param>
        private void WriteItemContainerElement(XmlWriter writer, XmlClass xmlClass, XmlProperty property, Type itemType, XmlEnumerableTypeCollection itemTypes)
        {
            List<Type> candidates = new List<Type>(GetItemCandidates(itemType, itemTypes));

            writer.WriteStartElement(XSD_PREFIX, "element", XSD_NAMESPACE);
            writer.WriteAttributeString("name", property.Name);
            writer.WriteAttributeString("minOccurs", "0");

            if (includeAnnotation)
            {
                List<string> lines = BuildPropertyAnnotation(xmlClass, property);
                if (candidates.Count > 0)
                {
                    List<string> candidateNames = new List<string>();
                    foreach (Type candidate in candidates)
                    {
                        candidateNames.Add(elementNames.ContainsKey(candidate) ? elementNames[candidate] : candidate.Name);
                    }
                    lines.Add(String.Format("成员元素名称为类型短名，可为：{0}（成员按类型标识区分）。", String.Join("、", candidateNames.ToArray())));
                }
                WriteAnnotation(writer, lines);
            }

            writer.WriteStartElement(XSD_PREFIX, "complexType", XSD_NAMESPACE);
            writer.WriteStartElement(XSD_PREFIX, "choice", XSD_NAMESPACE);
            writer.WriteAttributeString("minOccurs", "0");
            writer.WriteAttributeString("maxOccurs", "unbounded");

            foreach (Type candidate in candidates)
            {
                writer.WriteStartElement(XSD_PREFIX, "element", XSD_NAMESPACE);
                writer.WriteAttributeString("name", GetItemElementName(candidate));
                writer.WriteAttributeString("type", GetItemTypeReference(candidate));
                writer.WriteAttributeString("minOccurs", "0");
                writer.WriteAttributeString("maxOccurs", "unbounded");
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        /// <summary>
        /// 写宽松元素（无法定位类型的属性）
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="property"></param>
        private void WriteLaxElement(XmlWriter writer, XmlClass xmlClass, XmlProperty property)
        {
            writer.WriteStartElement(XSD_PREFIX, "element", XSD_NAMESPACE);
            writer.WriteAttributeString("name", property.Name);
            writer.WriteAttributeString("type", "xs:anyType");
            writer.WriteAttributeString("minOccurs", "0");
            if (includeAnnotation)
            {
                WriteAnnotation(writer, BuildPropertyAnnotation(xmlClass, property));
            }
            writer.WriteEndElement();
        }

        /// <summary>
        /// 写 type-id 属性
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="allowedTypes">限定允许的类型；为空表示本站点全部已收集类型</param>
        private void WriteTypeIdAttribute(XmlWriter writer, IList<Type> allowedTypes)
        {
            writer.WriteStartElement(XSD_PREFIX, "attribute", XSD_NAMESPACE);
            writer.WriteAttributeString("name", XmlClass.PROPERTY_TYPE_ID);
            writer.WriteAttributeString("use", "required");

            if (includeAnnotation)
            {
                List<string> lines = new List<string>();
                lines.Add("类型标识：平台序列化时对每个元素写出，反序列化依赖它定位具体类型，不可省略。");
                WriteAnnotation(writer, lines);
            }

            writer.WriteStartElement(XSD_PREFIX, "simpleType", XSD_NAMESPACE);
            writer.WriteStartElement(XSD_PREFIX, "restriction", XSD_NAMESPACE);
            writer.WriteAttributeString("base", "xs:string");

            if (mode == XmlSchemaMode.Strict)
            {
                List<Type> types = allowedTypes == null ? collectedTypes : new List<Type>(allowedTypes);
                foreach (Type type in types)
                {
                    XmlClass xmlClass;
                    if (!collectedClasses.TryGetValue(type, out xmlClass))
                    {
                        continue;
                    }

                    writer.WriteStartElement(XSD_PREFIX, "enumeration", XSD_NAMESPACE);
                    writer.WriteAttributeString("value", xmlClass.Id.ToString());
                    if (includeAnnotation)
                    {
                        List<string> lines = new List<string>();
                        lines.Add(String.Format("{0}（{1}）", elementNames[type], type.FullName));
                        WriteAnnotation(writer, lines);
                    }
                    writer.WriteEndElement();
                }
            }
            else
            {
                writer.WriteStartElement(XSD_PREFIX, "pattern", XSD_NAMESPACE);
                writer.WriteAttributeString("value", "[0-9a-fA-F]{32}");
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        #endregion

        #region 类型引用与说明

        /// <summary>
        /// 取属性的 XSD 类型引用
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        private string GetPropertyTypeReference(XmlProperty property)
        {
            return GetSimpleTypeReference(property.DataType);
        }

        /// <summary>
        /// 取集合成员元素的类型引用
        /// </summary>
        /// <param name="itemType"></param>
        /// <returns></returns>
        private string GetItemTypeReference(Type itemType)
        {
            string typeName;
            if (typeNames.TryGetValue(itemType, out typeName))
            {
                return typeName;
            }

            return GetSimpleTypeReference(itemType);
        }

        /// <summary>
        /// 取集合成员的元素名（复杂类型用类型短名，简单类型用类型名）
        /// </summary>
        /// <param name="itemType"></param>
        /// <returns></returns>
        private string GetItemElementName(Type itemType)
        {
            string elementName;
            if (elementNames.TryGetValue(itemType, out elementName))
            {
                return elementName;
            }

            return itemType.Name;
        }

        /// <summary>
        /// 简单类型的 XSD 类型引用（对应 kernel.Plain 的文本格式）
        /// </summary>
        /// <param name="dataType"></param>
        /// <returns></returns>
        private string GetSimpleTypeReference(Type dataType)
        {
            if (dataType == null)
            {
                return "xs:string";
            }

            Type type = dataType;
            if (type.IsArray)
            {
                // 可 Plain 序列化的数组整体写成一个属性值（逗号分隔）
                return CSV_LITERAL;
            }

            if (type.IsEnum)
            {
                return RegisterEnumTypeName(type);
            }

            if (type == typeof(string))
            {
                return "xs:string";
            }
            if (type == typeof(bool))
            {
                return "BooleanLiteral";
            }
            if (type == typeof(char))
            {
                return "CharLiteral";
            }
            if (type == typeof(byte))
            {
                return "xs:unsignedByte";
            }
            if (type == typeof(sbyte))
            {
                return "xs:byte";
            }
            if (type == typeof(short))
            {
                return "xs:short";
            }
            if (type == typeof(ushort))
            {
                return "xs:unsignedShort";
            }
            if (type == typeof(int))
            {
                return "xs:int";
            }
            if (type == typeof(uint))
            {
                return "xs:unsignedInt";
            }
            if (type == typeof(long))
            {
                return "xs:long";
            }
            if (type == typeof(ulong))
            {
                return "xs:unsignedLong";
            }
            if (type == typeof(decimal))
            {
                return "DecimalLiteral";
            }
            if (type == typeof(double))
            {
                return "xs:double";
            }
            if (type == typeof(float))
            {
                return "xs:float";
            }
            if (type == typeof(DateTime))
            {
                return "DateTimeLiteral";
            }
            if (type == typeof(DateTimeOffset))
            {
                return "DateTimeOffsetLiteral";
            }
            if (type == typeof(DateOnly))
            {
                return "DateLiteral";
            }
            if (type == typeof(TimeOnly))
            {
                return "TimeLiteral";
            }
            if (type == typeof(TimeSpan))
            {
                return "TimeSpanLiteral";
            }
            if (type == typeof(Comb))
            {
                return "CombLiteral";
            }
            if (type == typeof(Version))
            {
                return "VersionLiteral";
            }

            // 其它类型（DataKey、Type、IPAddress、Expression、TypedEnum 等）平台都按文本序列化，这里不做格式强制
            return "xs:string";
        }

        /// <summary>
        /// 类型级说明
        /// </summary>
        /// <param name="xmlClass"></param>
        /// <returns></returns>
        private List<string> BuildTypeAnnotation(XmlClass xmlClass)
        {
            List<string> lines = new List<string>();
            if (!includeAnnotation)
            {
                return lines;
            }

            string displayName = kernel.Resource.GetString(xmlClass.Type);
            lines.Add(String.Format("类型 {0}{1}", xmlClass.Type.FullName,
                                    String.IsNullOrEmpty(displayName) ? String.Empty : "（" + displayName + "）"));
            lines.Add(String.Format("类型标识（type-id）：{0}", xmlClass.Id.ToString()));

            if (XmlSerializationType.IsAssignableFrom(xmlClass.Type))
            {
                lines.Add("该类型实现了 IXmlSerialization，内容结构由类型自身决定，XSD 只做宽松约束。");
            }

            foreach (IXmlSchemaAnnotationProvider provider in annotationProviders)
            {
                try
                {
                    provider.AnnotateType(kernel, xmlClass, lines);
                }
                catch (Exception)
                {
                    // 说明提供者异常不影响 XSD 生成
                }
            }

            return lines;
        }

        /// <summary>
        /// 属性级说明（序列化层可直接推导的部分 + 扩展提供者补充）
        /// </summary>
        /// <param name="xmlClass"></param>
        /// <param name="property"></param>
        /// <returns></returns>
        private List<string> BuildPropertyAnnotation(XmlClass xmlClass, XmlProperty property)
        {
            List<string> lines = new List<string>();
            if (!includeAnnotation)
            {
                return lines;
            }

            string displayName = kernel.Resource.GetPropertyString(xmlClass.Type, property.Name);
            string comment = kernel.Resource.GetPropertyComment(xmlClass.Type, property.Name);

            StringBuilder header = new StringBuilder();
            header.Append("字段 ").Append(property.Name);
            if (!String.IsNullOrEmpty(displayName))
            {
                header.Append("（").Append(displayName).Append("）");
            }
            header.Append("；数据类型：").Append(GetTypeDescription(property));
            lines.Add(header.ToString());

            if (!String.IsNullOrEmpty(comment))
            {
                lines.Add(comment);
            }

            if (property.IgnoreValue != null)
            {
                lines.Add(String.Format("可省略：等于 “{0}” 时平台不写出该字段（省略即视为该值）。", FormatIgnoreValue(property.IgnoreValue)));
            }
            else if (property.DataType != null && !property.DataType.IsValueType)
            {
                lines.Add("可省略：为空时平台不写出该字段。");
            }

            if (property.IgnoreDynamicPredictType != null)
            {
                lines.Add(String.Format("条件出现：由 {0} 判断，满足条件时不写出该字段。", property.IgnoreDynamicPredictType.Name));
            }

            if (property.IgnorePredictType != null)
            {
                lines.Add(String.Format("条件出现：由 {0} 判断（生成 XSD 时已按该条件裁剪）。", property.IgnorePredictType.Name));
            }

            XmlElementPlainProperty elementPlain = property as XmlElementPlainProperty;
            if (elementPlain != null)
            {
                if (elementPlain.IsRaw)
                {
                    lines.Add("内容为直接的 Xml 或 Json 片段（原样写入，不做转义）。");
                }
                else if (elementPlain.Cdata)
                {
                    lines.Add("内容以 CDATA 段写出。");
                }
                else
                {
                    lines.Add("内容为文本（Xml 转义）。");
                }
            }

            if (property.DataType != null && property.DataType.IsArray)
            {
                lines.Add("该字段为数组，整体写成一个逗号分隔值（CSV）：含逗号或引号的项用半角双引号包裹，引号自身写成两个引号。");
            }

            foreach (IXmlSchemaAnnotationProvider provider in annotationProviders)
            {
                try
                {
                    provider.AnnotateProperty(kernel, xmlClass, property, lines);
                }
                catch (Exception)
                {
                    // 说明提供者异常不影响 XSD 生成
                }
            }

            return lines;
        }

        /// <summary>
        /// 取属性数据类型的可读描述（含集合成员）
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        private string GetTypeDescription(XmlProperty property)
        {
            XmlEnumerableProperty enumerable = property as XmlEnumerableProperty;
            if (enumerable != null)
            {
                return GetItemTypesDescription(enumerable.ItemType, enumerable.ItemTypes);
            }

            XmlArrayProperty array = property as XmlArrayProperty;
            if (array != null)
            {
                return GetItemTypesDescription(array.ItemType, array.ItemTypes);
            }

            XmlComplexProperty complex = property as XmlComplexProperty;
            if (complex != null)
            {
                IList<Type> candidates = GetComplexCandidates(complex);
                if (candidates.Count == 1)
                {
                    return candidates[0].FullName;
                }

                List<string> names = new List<string>();
                foreach (Type candidate in candidates)
                {
                    names.Add(candidate.FullName);
                }

                return candidates.Count == 0
                           ? complex.DataType.FullName + "（自定义序列化）"
                           : complex.DataType.FullName + "（候选：" + String.Join("、", names.ToArray()) + "）";
            }

            Type dataType = property.DataType;
            if (dataType == null)
            {
                return "未知";
            }

            return dataType.IsArray
                       ? dataType.GetElementType().FullName + "[]"
                       : dataType.FullName;
        }

        /// <summary>
        /// 集合成员类型描述
        /// </summary>
        /// <param name="itemType"></param>
        /// <param name="itemTypes"></param>
        /// <returns></returns>
        private static string GetItemTypesDescription(Type itemType, XmlEnumerableTypeCollection itemTypes)
        {
            if (itemType != null)
            {
                return itemType.FullName + " 集合";
            }

            if (itemTypes == null)
            {
                return "集合";
            }

            List<string> names = new List<string>();
            foreach (Type type in itemTypes)
            {
                names.Add(type.FullName);
            }

            return "集合（候选：" + String.Join("、", names.ToArray()) + "）";
        }

        /// <summary>
        /// 格式化忽略值（复用 Plain 的文本口径，与平台写出的字面量一致）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private string FormatIgnoreValue(object value)
        {
            if (value == null)
            {
                return "空";
            }

            try
            {
                return kernel.Plain.Serialize(value);
            }
            catch (Exception)
            {
                return value.ToString();
            }
        }

        /// <summary>
        /// 写 annotation/documentation
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="lines"></param>
        private static void WriteAnnotation(XmlWriter writer, IList<string> lines)
        {
            if (lines == null || lines.Count == 0)
            {
                return;
            }

            List<string> filtered = new List<string>();
            foreach (string line in lines)
            {
                if (!String.IsNullOrEmpty(line))
                {
                    filtered.Add(line);
                }
            }

            if (filtered.Count == 0)
            {
                return;
            }

            writer.WriteStartElement(XSD_PREFIX, "annotation", XSD_NAMESPACE);
            writer.WriteStartElement(XSD_PREFIX, "documentation", XSD_NAMESPACE);
            writer.WriteString(String.Join("\n", filtered.ToArray()));
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        #endregion
    }
}
