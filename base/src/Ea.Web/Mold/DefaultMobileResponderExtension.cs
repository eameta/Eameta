using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("b2499f03-1b21-412b-b5df-971ea586a63c")] //039f49b2211b2b41b5df971ea586a63c
public sealed class DefaultMobileResponderExtension : WebFormResponderExtension
{
    /// <summary>
    /// 是否启用（默认不启用）
    /// </summary>
    [XmlIgnoreValue(false)]
    public bool Enable
    {
        get;
        set;
    }
}
