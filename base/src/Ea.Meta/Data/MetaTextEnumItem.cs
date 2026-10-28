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
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data;

/// <summary>
/// 文本元枚举项
/// </summary>
[XmlSerializable]
[GuidAttribute("0ac15cac-ca22-452e-a851-c59d10a1a7f2")] //ac5cc10a22ca2e45a851c59d10a1a7f2
public sealed class MetaTextEnumItem : SecondaryMetaModelWithDisplayName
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
    /// 标识：既存进业务字段的值，又作为元数据路径索引
    /// </summary>
    public string Key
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
        return Key;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override SecondaryMetaModelPathSegment CreatePathSegment()
    {
        return SecondaryMetaModelPathSegment.Create(nameof(MetaTextEnumItems.Items), Key);
    }
}
