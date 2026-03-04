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
