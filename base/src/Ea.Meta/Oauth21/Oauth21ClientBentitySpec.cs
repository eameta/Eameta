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
using Ea.Xml;

namespace Ea.Oauth21;

/// <summary>
/// OAuth 2.1 客户端规格（RFC 7591 动态注册的客户端）。
/// <para>
/// 客户端密钥只保存 SHA-256 摘要，明文仅在注册响应中出现一次。
/// </para>
/// </summary>
[MetaModelRequires(typeof(Bentity))]
[XmlSerializable]
[GuidAttribute("6a2f1f4e-2b3c-4d5e-8f90-1a2b3c4d5e01")] //4e1f2f6a3c2b5e4d8f901a2b3c4d5e01
public sealed class Oauth21ClientBentitySpec : BentitySpec
{
    /// <summary>
    /// 客户端标识
    /// </summary>
    public string ClientIdBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 客户端标识
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(64)]
    public TextBfield ClientIdBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 客户端密钥摘要（公开客户端为空）
    /// </summary>
    public string ClientSecretHashBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 客户端密钥摘要（公开客户端为空）
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(64)]
    public TextBfield ClientSecretHashBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 客户端名称
    /// </summary>
    public string ClientNameBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 客户端名称
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(80)]
    public TextBfield ClientNameBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 允许的重定向地址（JSON 数组文本）
    /// </summary>
    public string RedirectUrisBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 允许的重定向地址（JSON 数组文本）
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(200)]
    public TextBfield RedirectUrisBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 允许的授权类型（JSON 数组文本）
    /// </summary>
    public string GrantTypesBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 允许的授权类型（JSON 数组文本）
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(200)]
    public TextBfield GrantTypesBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 允许的授权范围
    /// </summary>
    public string ScopeBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 允许的授权范围
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(200)]
    public TextBfield ScopeBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 注册时间
    /// </summary>
    public string CreatedAtBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 注册时间
    /// </summary>
    [XmlIgnore]
    [DateTimeOffsetHighBfieldDescription]
    public DateTimeOffsetHighBfield CreatedAtBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 已停用
    /// </summary>
    public string DisabledBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 已停用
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
            FieldBits.Or(ClientIdBfield.EntityFieldBits);
            FieldBits.Or(ClientSecretHashBfield.EntityFieldBits);
            FieldBits.Or(ClientNameBfield.EntityFieldBits);
            FieldBits.Or(RedirectUrisBfield.EntityFieldBits);
            FieldBits.Or(GrantTypesBfield.EntityFieldBits);
            FieldBits.Or(ScopeBfield.EntityFieldBits);
            FieldBits.Or(CreatedAtBfield.EntityFieldBits);
            FieldBits.Or(DisabledBfield.EntityFieldBits);
            FieldBits = FieldBits.AsReadOnly();
        }
    }
}
