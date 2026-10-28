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

namespace Ea.Xml
{
    /// <summary>
    /// XSD 生成模式
    /// </summary>
    /// <remarks>
    /// <para>两种模式描述同一份元数据 XML 结构，差异只在“严格程度”，对应两类用途：</para>
    /// <para>1. <see cref="Loose"/>：元素顺序自由、同一元素可重复出现，type-id 用格式约束（32 位 16 进制）。
    /// 面向“AI 编程工具依据 XSD 生成元数据”，尽可能不误报。</para>
    /// <para>2. <see cref="Strict"/>：元素顺序与平台序列化输出完全一致（先元素属性、后集合属性，各自按名排序），
    /// type-id 枚举本站点已注册的类型标识。面向“平台校验生成的元数据”，尽可能不漏报。</para>
    /// </remarks>
    public enum XmlSchemaMode
    {
        /// <summary>
        /// 宽松模式（AI 生成用）
        /// </summary>
        Loose = 0,

        /// <summary>
        /// 严格模式（平台校验用）
        /// </summary>
        Strict = 1,
    }
}
