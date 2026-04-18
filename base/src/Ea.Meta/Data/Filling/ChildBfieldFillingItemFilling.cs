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
using Ea.Data;
using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Filling;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("a9028703-fe4c-401b-b146-eef93c2fd36a")] //038702a94cfe1b40b146eef93c2fd36a
public sealed class ChildBfieldFillingItemFilling : BentityFilling
{
    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public ChildBfieldFillingItem Parent
    {
        get { return (ChildBfieldFillingItem)ParentModel; }
        internal set { SetParentMetaModel(value); }
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override Bentity TargetBentity
    {
        get { return Parent.TargetChildBfield.ChildBentity; }
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override string TargetSourcePrefix => Parent.Target.GlobalName;

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override ExpressionResource ExpressionResource => Parent.FillingExpressionResource;

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override SecondaryMetaModelPathSegment CreatePathSegment()
    {
        return SecondaryMetaModelPathSegment.Create(nameof(ChildBfieldFillingItem.Filling));
    }
}
