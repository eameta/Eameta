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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Source;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Filling;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("76028703-505f-477a-a8ec-53df4dab82cb")] //038702765f507a47a8ec53df4dab82cb
public sealed class ChildBfieldFillingItemDataSources : DataSources
{
    private ChildBfieldFillingItem parent;

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public ChildBfieldFillingItem Parent
    {
        get { return parent; }
        internal set
        {
            parent = value;
            SetParentMetaModel(value);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public override Comb DataResourceOwnerId => Parent?.Id ?? Comb.Empty;

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override SecondaryMetaModelPathSegment CreatePathSegment()
    {
        return SecondaryMetaModelPathSegment.Create(nameof(ChildBfieldFillingItem.DataSources));
    }

    /// <summary>
    /// 是否允许多数据源
    /// </summary>
    public override bool EnableMultiple
    {
        get { return true; }
    }
}
