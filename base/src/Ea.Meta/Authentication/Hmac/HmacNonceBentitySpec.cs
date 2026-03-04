using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Field;
using Ea.Xml;

namespace Ea.Authentication.Hmac;

/// <summary>
/// HMAC唯一码表规格
/// </summary>
[MetaModelRequires(typeof(Bentity))]
[XmlSerializable]
[GuidAttribute("5f299e03-a4b0-4c20-b51c-399bca3a41b7")] //039e295fb0a4204cb51c399bca3a41b7
public sealed class HmacNonceBentitySpec : BentitySpec
{
    /// <summary>
    /// 
    /// </summary>
    public string AccessKeyBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    [FieldBfieldDescription(IsEmptiable = false)]
    public CombBfield AccessKeyBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string NonceBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(32)]
    public TextBfield NonceBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 创建时间
    /// </summary>
    public string CreatingAtBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    [DateTimeBfieldDescription(DateTimePrecise.Second, IsEmptiable = false)]
    public DateTimeBfield CreatingAtBfield
    {
        get;
        private set;
    }
}
