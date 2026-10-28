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

using Ea.Meta;
using Ea.PlainSerialization;
using Ea.Properties;
using Ea.Xml;
using ReverseMarkdown.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("8e8da303-87b8-42bf-9a39-846a7a2022e5")] //03a38d8eb887bf429a39846a7a2022e5
public sealed class MetaEnumItem: SecondaryMetaModelWithDisplayName
{
    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public MetaModel Parent
    {
        get;
        internal set;
    }

    /// <summary>
    /// 上级元模型（项集），PrimaryModel 等均依赖本属性向上追溯
    /// </summary>
    public override IMetaModel ParentModel
    {
        get { return Parent; }
    }

    /// <summary>
    /// 
    /// </summary>
    public int Id
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return $"{Id}";
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override SecondaryMetaModelPathSegment CreatePathSegment()
    {
        return SecondaryMetaModelPathSegment.Create(nameof(MetaEnumItems.Items), Id);
    }
}
