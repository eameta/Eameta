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
    /// 元模型语义说明提供者：把序列化层看不到的约束（必填、取值范围、条件出现等）补进 XSD 的 annotation。
    /// </summary>
    /// <remarks>
    /// 由内核扩展扫描（<c>kernel.Extension</c>）自动收集实现类；没有实现时，生成器只输出从 <see cref="XmlProperty"/>
    /// 能直接推导的说明（省略语义、条件忽略、枚举值域、CDATA/原始片段等）。
    /// </remarks>
    public interface IXmlSchemaAnnotationProvider
    {
        /// <summary>
        /// 追加类型级说明。
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <param name="xmlClass">类型对应的 Xml 类信息。</param>
        /// <param name="lines">说明行集合（追加即可）。</param>
        void AnnotateType(Kernel kernel, XmlClass xmlClass, IList<string> lines);

        /// <summary>
        /// 追加属性级说明。
        /// </summary>
        /// <param name="kernel">内核。</param>
        /// <param name="xmlClass">属性所属类型。</param>
        /// <param name="property">属性。</param>
        /// <param name="lines">说明行集合（追加即可）。</param>
        void AnnotateProperty(Kernel kernel, XmlClass xmlClass, XmlProperty property, IList<string> lines);
    }
}
