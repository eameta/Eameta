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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Field;
using Ea.Data.Spec;
using Ea.Logging;
using Ea.Xml;

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 摘要片段状态表规格：一行记录"某张摘要表的某个时间片段的刷新状态"。
    /// 用 BentitySpec 而不是嵌入实体文件：表名/字段名可在设计期指定，
    /// 且与平台其它系统表（BatchProcessing、Oauth21* 等）保持一致。
    /// </summary>
    [AuditIgnore]
    [BentityDescription(TokenBfield = nameof(EntityNameBfieldName))]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("b3c7d0a4-58e2-4c31-9f6d-1a2b3c4d5e6f")]
    public sealed class DigestSectionBentitySpec : BentitySpec
    {
        /// <summary>
        /// 默认实体名。
        /// <para>
        /// 不能以下划线开头（如指南里的 <c>_DigestSection</c>）：<c>Entity.Validate</c> 用
        /// <see cref="ArgumentValidation.IsVariableName"/>（^[a-zA-Z][_a-zA-Z0-9]*$）校验表名，
        /// 下划线开头会抛「实体表名称不符合命名规范」，整张表建不出来。
        /// </para>
        /// </summary>
        public const string ENTITY_NAME = "DigestSection";

        /// <summary>
        /// 所属摘要表名字段（配置项）
        /// </summary>
        public string EntityNameBfieldName { get; set; }

        /// <summary>
        /// 所属摘要表名字段
        /// </summary>
        [TextBfieldDescription(200)]
        public TextBfield EntityNameBfield { get; private set; }

        /// <summary>
        /// 片段起始时间字段（配置项）
        /// </summary>
        public string StartingTimeBfieldName { get; set; }

        /// <summary>
        /// 片段起始时间字段。
        /// 用高精度时间而不是 DateTime：与平台其它系统表一致，
        /// 并避开各数据库 DateTime 精度差异导致的"同一片段算两次对不上"。
        /// </summary>
        [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Min)]
        public DateTimeOffsetHighBfield StartingTimeBfield { get; private set; }

        /// <summary>
        /// 状态字段（配置项）
        /// </summary>
        public string StatusBfieldName { get; set; }

        /// <summary>
        /// 状态字段（存 <see cref="DigestSectionStatus"/> 的整数值）
        /// </summary>
        [Int32BfieldDescription]
        public Int32Bfield StatusBfield { get; private set; }
    }
}
