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
    /// 通用的元模型语义说明提供者：按资源项给生成的 XSD 补上序列化层看不到的约束
    /// （省略时的默认语义、取值域、引用关系、平台副作用等）。
    /// </summary>
    /// <remarks>
    /// <para>说明文本全部来自资源，代码里不嵌入文字，键名规则为：</para>
    /// <list type="bullet">
    /// <item><description>类型级：<c>TypeRes_{类型全名}_Schema</c>（等价于以 <see cref="RES_NAME_SCHEMA"/> 为 localName 取类型资源文本）；</description></item>
    /// <item><description>属性级：<c>Property_{类型全名}_{属性名}_Schema</c>（等价于以 <see cref="RES_NAME_SCHEMA"/> 为文本名取属性资源文本）。</description></item>
    /// </list>
    /// <para>类型全名按平台资源规则转写：<c>.</c> 换成 <c>_</c>，名字里原有的 <c>_</c> 写成 <c>__</c>。</para>
    /// <para>资源值可以写成多行，每行成为一条说明。资源里没有对应项时跳过，
    /// 因此为更多元模型补语义只需要补资源项，不必改这里的代码。</para>
    /// <para>含 <c>{0}</c> 这类占位符的资源项视为需要运行时参数，由专用提供者填充，这里跳过。</para>
    /// </remarks>
    public sealed class ResourceSchemaAnnotationProvider : IXmlSchemaAnnotationProvider
    {
        /// <summary>
        /// 语义说明的文本名（资源键后缀）
        /// </summary>
        public const string RES_NAME_SCHEMA = "Schema";

        /// <summary>
        /// 资源值里的换行分隔（资源文件可能是 CRLF 或 LF，两种都要认）
        /// </summary>
        private static readonly string[] LINE_SEPARATORS = new string[] { "\r\n", "\n", "\r" };

        /// <summary>
        /// 追加类型级说明
        /// </summary>
        /// <param name="kernel">内核</param>
        /// <param name="xmlClass">类型对应的 Xml 类信息</param>
        /// <param name="lines">说明行集合</param>
        void IXmlSchemaAnnotationProvider.AnnotateType(Kernel kernel, XmlClass xmlClass, IList<string> lines)
        {
            if (kernel == null || xmlClass == null || xmlClass.Type == null || lines == null)
            {
                return;
            }

            AppendLines(lines, kernel.Resource.GetString(xmlClass.Type, RES_NAME_SCHEMA));
        }

        /// <summary>
        /// 追加属性级说明
        /// </summary>
        /// <param name="kernel">内核</param>
        /// <param name="xmlClass">属性所属类型</param>
        /// <param name="property">属性</param>
        /// <param name="lines">说明行集合</param>
        void IXmlSchemaAnnotationProvider.AnnotateProperty(Kernel kernel, XmlClass xmlClass, XmlProperty property, IList<string> lines)
        {
            if (kernel == null || xmlClass == null || xmlClass.Type == null || property == null || lines == null)
            {
                return;
            }

            string text = kernel.Resource.GetPropertyRes(xmlClass.Type, property.Name, RES_NAME_SCHEMA);
            if (HasPlaceholder(text))
            {
                // 需要运行时参数的说明由专用提供者填充，避免把模板原文写进 XSD
                return;
            }

            AppendLines(lines, text);
        }

        /// <summary>
        /// 按多行文本追加说明行（空行忽略）
        /// </summary>
        /// <param name="lines">说明行集合</param>
        /// <param name="text">资源文本</param>
        private static void AppendLines(IList<string> lines, string text)
        {
            if (String.IsNullOrEmpty(text))
            {
                return;
            }

            foreach (string line in text.Split(LINE_SEPARATORS, StringSplitOptions.None))
            {
                if (!String.IsNullOrEmpty(line))
                {
                    lines.Add(line);
                }
            }
        }

        /// <summary>
        /// 判断资源文本是否含 <c>{数字}</c> 形式的占位符
        /// </summary>
        /// <param name="text">资源文本</param>
        /// <returns></returns>
        private static bool HasPlaceholder(string text)
        {
            if (String.IsNullOrEmpty(text))
            {
                return false;
            }

            int start = text.IndexOf('{');
            while (start >= 0)
            {
                int end = text.IndexOf('}', start + 1);
                if (end > start + 1 && IsAllDigits(text, start + 1, end))
                {
                    return true;
                }

                start = text.IndexOf('{', start + 1);
            }

            return false;
        }

        /// <summary>
        /// 判断区间内是否全为数字
        /// </summary>
        /// <param name="text">文本</param>
        /// <param name="start">起始下标（含）</param>
        /// <param name="end">结束下标（不含）</param>
        /// <returns></returns>
        private static bool IsAllDigits(string text, int start, int end)
        {
            for (int index = start; index < end; index++)
            {
                if (!Char.IsDigit(text[index]))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
