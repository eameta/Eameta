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
using System.Text;
using System.Xml;
using System.Xml.Schema;

namespace Ea.Xml
{
    /// <summary>
    /// XSD 校验错误项
    /// </summary>
    public sealed class XmlSchemaValidationError
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="severity"></param>
        /// <param name="message"></param>
        /// <param name="lineNumber"></param>
        /// <param name="linePosition"></param>
        public XmlSchemaValidationError(XmlSeverityType severity, string message, int lineNumber, int linePosition)
        {
            Severity = severity;
            Message = message;
            LineNumber = lineNumber;
            LinePosition = linePosition;
        }

        /// <summary>
        /// 严重程度（Error / Warning）
        /// </summary>
        public XmlSeverityType Severity
        {
            get;
        }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Message
        {
            get;
        }

        /// <summary>
        /// 行号（1 起；无行号信息时为 0）
        /// </summary>
        public int LineNumber
        {
            get;
        }

        /// <summary>
        /// 列号（1 起；无行号信息时为 0）
        /// </summary>
        public int LinePosition
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            string location = LineNumber > 0
                                  ? String.Format("[{0},{1}] ", LineNumber, LinePosition)
                                  : String.Empty;
            return String.Format("{0}{1}：{2}", location, Severity == XmlSeverityType.Warning ? "警告" : "错误", Message);
        }
    }

    /// <summary>
    /// XSD 校验结果
    /// </summary>
    public sealed class XmlSchemaValidationResult
    {
        private readonly List<XmlSchemaValidationError> errors = new List<XmlSchemaValidationError>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isValid"></param>
        public XmlSchemaValidationResult(bool isValid)
        {
            IsValid = isValid;
        }

        /// <summary>
        /// 是否通过校验（不区分警告）
        /// </summary>
        public bool IsValid
        {
            get;
            private set;
        }

        /// <summary>
        /// 错误与警告清单
        /// </summary>
        public IList<XmlSchemaValidationError> Errors
        {
            get { return errors.AsReadOnly(); }
        }

        /// <summary>
        /// 是否只有警告没有错误
        /// </summary>
        public bool HasWarningOnly
        {
            get
            {
                if (!IsValid)
                {
                    return false;
                }

                return errors.Count > 0;
            }
        }

        /// <summary>
        /// 追加错误项
        /// </summary>
        /// <param name="error"></param>
        /// <returns></returns>
        public XmlSchemaValidationResult Add(XmlSchemaValidationError error)
        {
            if (error != null)
            {
                errors.Add(error);
                if (error.Severity == XmlSeverityType.Error)
                {
                    IsValid = false;
                }
            }

            return this;
        }

        /// <summary>
        /// 错误清单文本（每行一项，可直接给 AI 或日志）
        /// </summary>
        /// <returns></returns>
        public string GetErrorText()
        {
            if (errors.Count == 0)
            {
                return String.Empty;
            }

            StringBuilder builder = new StringBuilder();
            foreach (XmlSchemaValidationError error in errors)
            {
                builder.AppendLine(error.ToString());
            }

            return builder.ToString();
        }
    }

    /// <summary>
    /// 元数据 Xml 的 XSD 校验器。
    /// </summary>
    /// <remarks>
    /// <para>用于校验“按 XSD 生成/导入的元数据是否符合规范”。校验基于 .NET 的 <see cref="XmlSchemaSet"/>
    /// （XSD 1.0，不支持 1.1 的断言），因此只能校验结构与字面量格式：</para>
    /// <para>1. 能校验：元素/属性名、嵌套关系、type-id 取值、成员类型、简单值格式、必需属性是否缺失。</para>
    /// <para>2. 不能校验：条件出现（XmlIgnoreValue/动态忽略）、业务语义（元数据路径匹配、唯一约束等），
    /// 后者由平台反序列化与初始化过程负责。</para>
    /// <para>3. 本校验不做任何阻断，只产出结果；是否阻断由调用方决定（默认告警）。</para>
    /// </remarks>
    public sealed class XmlSchemaValidator
    {
        /// <summary>
        /// 创建 schema 集合（可复用，避免重复编译 schema）
        /// </summary>
        /// <param name="xsd">XSD 文本。</param>
        /// <returns>已编译的 schema 集合。</returns>
        public static XmlSchemaSet CreateSchemaSet(string xsd)
        {
            ArgumentValidation.CheckEmpty(nameof(xsd), xsd);

            XmlSchemaSet schemaSet = new XmlSchemaSet();
            schemaSet.XmlResolver = null;
            using (StringReader reader = new StringReader(xsd))
            {
                schemaSet.Add(null, XmlReader.Create(reader));
            }
            schemaSet.Compile();
            return schemaSet;
        }

        /// <summary>
        /// 校验 Xml 是否符合 XSD
        /// </summary>
        /// <param name="xsd">XSD 文本。</param>
        /// <param name="xml">待校验的 Xml 文本。</param>
        /// <returns>校验结果。</returns>
        public static XmlSchemaValidationResult Validate(string xsd, string xml)
        {
            XmlSchemaSet schemaSet;
            try
            {
                schemaSet = CreateSchemaSet(xsd);
            }
            catch (Exception ex)
            {
                // XSD 自身有问题：按错误返回，不抛出（校验入口需要可告警而不中断）
                return new XmlSchemaValidationResult(false)
                    .Add(new XmlSchemaValidationError(XmlSeverityType.Error, "XSD 无法编译：" + EaException.Brief(ex), 0, 0));
            }

            return Validate(schemaSet, xml);
        }

        /// <summary>
        /// 校验 Xml 是否符合 XSD（复用已编译的 schema 集合）
        /// </summary>
        /// <param name="schemaSet">已编译的 schema 集合。</param>
        /// <param name="xml">待校验的 Xml 文本。</param>
        /// <returns>校验结果。</returns>
        public static XmlSchemaValidationResult Validate(XmlSchemaSet schemaSet, string xml)
        {
            ArgumentValidation.CheckNull(nameof(schemaSet), schemaSet);
            ArgumentValidation.CheckEmpty(nameof(xml), xml);

            XmlSchemaValidationResult result = new XmlSchemaValidationResult(true);

            XmlReaderSettings settings = new XmlReaderSettings();
            settings.ValidationType = ValidationType.Schema;
            settings.Schemas = schemaSet;
            settings.ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings;
            settings.DtdProcessing = DtdProcessing.Prohibit;
            settings.XmlResolver = null;
            settings.ValidationEventHandler += delegate (object sender, ValidationEventArgs args)
                                                 {
                                                     XmlSchemaValidationError error = new XmlSchemaValidationError(
                                                         args.Severity,
                                                         args.Message,
                                                         args.Exception == null ? 0 : args.Exception.LineNumber,
                                                         args.Exception == null ? 0 : args.Exception.LinePosition);
                                                     result.Add(error);
                                                 };

            try
            {
                using (StringReader stringReader = new StringReader(xml))
                {
                    using (XmlReader reader = XmlReader.Create(stringReader, settings))
                    {
                        while (reader.Read())
                        {
                        }
                    }
                }
            }
            catch (System.Xml.XmlException ex)
            {
                result.Add(new XmlSchemaValidationError(XmlSeverityType.Error, "Xml 格式错误：" + ex.Message, ex.LineNumber, ex.LinePosition));
            }
            catch (Exception ex)
            {
                result.Add(new XmlSchemaValidationError(XmlSeverityType.Error, "校验失败：" + EaException.Brief(ex), 0, 0));
            }

            return result;
        }
    }
}
