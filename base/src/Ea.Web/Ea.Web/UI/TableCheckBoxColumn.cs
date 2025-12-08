using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Ea.Web.UI;

/// <summary>
/// 表选择列
/// </summary>
[XmlSerializable]
[SpecialParent(typeof(Table), false)]
[ControlTag(ControlTag.Repeatable)]
[GuidAttribute("32768a03-ecc7-45c3-b8d4-f601f9fbd48a")] //038a7632c7ecc345b8d4f601f9fbd48a
public class TableCheckBoxColumn: TableColumn
{
    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override string EntityName { get => base.EntityName; set => base.EntityName = value; }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override string BfieldName { get => base.BfieldName; set => base.BfieldName = value; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
    {
        base.Initialize4NewDesigningImpl(runningContext);
        SetDynamicPresence(Util.GetTypeFixedId(typeof(TableCheckBoxColumnDynamicPresence)));
    }
}
