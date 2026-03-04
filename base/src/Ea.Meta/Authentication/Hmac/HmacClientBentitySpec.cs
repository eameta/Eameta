using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Field;
using Ea.Properties;
using Ea.Security;
using Ea.Xml;

namespace Ea.Authentication.Hmac;

/// <summary>
/// HMAC客户端规格
/// </summary>
[MetaModelRequires(typeof(Bentity))]
[XmlSerializable]
[GuidAttribute("14299e03-64ef-4c30-a6c6-367ee1b4b896")] //039e2914ef64304ca6c6367ee1b4b896
public sealed class HmacClientBentitySpec : BentitySpec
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
    public string CommentBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(60)]
    public TextBfield CommentBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string LoginableBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    [SiciteBfieldDescription(typeof(LoginableBentitySpec), IsEmptiable = false, DeletingMode = CiteDeletingMode.Cascading)]
    public SiciteBfield LoginableBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string SignTypeBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    [EnumBfieldDescription(typeof(HashType))]
    public EnumBfield SignTypeBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string SecretKeyBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(64, MinLength = 32)]
    public TextBfield SecretKeyBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string DisabledBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    [BooleanBfieldDescription]
    public BooleanBfield DisabledBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 用于侦听变化
    /// </summary>
    [XmlIgnore]
    public EntityFieldBits FieldBits
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        if (Bentity != null)
        {
            FieldBits = new EntityFieldBits(Bentity.Entity);
            FieldBits.Or(CommentBfield.EntityFieldBits);
            FieldBits.Or(AccessKeyBfield.EntityFieldBits);
            FieldBits.Or(SignTypeBfield.EntityFieldBits);
            FieldBits.Or(SecretKeyBfield.EntityFieldBits);
            FieldBits.Or(DisabledBfield.EntityFieldBits);
            FieldBits = FieldBits.AsReadOnly();
        }
    }
}
