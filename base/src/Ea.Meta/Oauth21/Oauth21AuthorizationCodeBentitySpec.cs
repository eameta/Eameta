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
using Ea.Authentication;
using Ea.Data;
using Ea.Data.Field;
using Ea.Xml;

namespace Ea.Oauth21;

/// <summary>
/// OAuth 2.1 授权码规格。
/// <para>
/// 授权码只保存 SHA-256 摘要，且一次性使用（<see cref="UsedBfield"/>）。
/// PKCE 的 code_challenge 随码一起保存，换码时校验 S256。
/// </para>
/// </summary>
[MetaModelRequires(typeof(Bentity))]
[XmlSerializable]
[GuidAttribute("7b3e2a5f-3c4d-4e6f-9a01-2b3c4d5e6f02")] //5f2a3e7b4d3c6f4e9a012b3c4d5e6f02
public sealed class Oauth21AuthorizationCodeBentitySpec : BentitySpec
{
    /// <summary>
    /// 授权码摘要（SHA-256 十六进制小写）
    /// </summary>
    public string CodeHashBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 授权码摘要（SHA-256 十六进制小写）
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(64)]
    public TextBfield CodeHashBfield
    {
        get;
        private set;
    }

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
    /// 登录账号
    /// </summary>
    public string LoginableBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 登录账号
    /// </summary>
    [XmlIgnore]
    [SiciteBfieldDescription(typeof(LoginableBentitySpec))]
    public SiciteBfield LoginableBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 重定向地址
    /// </summary>
    public string RedirectUriBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 重定向地址
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(200)]
    public TextBfield RedirectUriBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// PKCE 的 code_challenge（S256）
    /// </summary>
    public string CodeChallengeBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// PKCE 的 code_challenge（S256）
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(128)]
    public TextBfield CodeChallengeBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 授权范围
    /// </summary>
    public string ScopeBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 授权范围
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(200)]
    public TextBfield ScopeBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 签发时间
    /// </summary>
    public string CreatedAtBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 签发时间
    /// </summary>
    [XmlIgnore]
    [DateTimeOffsetHighBfieldDescription]
    public DateTimeOffsetHighBfield CreatedAtBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 过期时间
    /// </summary>
    public string ExpiresAtBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 过期时间
    /// </summary>
    [XmlIgnore]
    [DateTimeOffsetHighBfieldDescription]
    public DateTimeOffsetHighBfield ExpiresAtBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 已使用（一次性）
    /// </summary>
    public string UsedBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 已使用（一次性）
    /// </summary>
    [XmlIgnore]
    [BooleanBfieldDescription]
    public BooleanBfield UsedBfield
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
            FieldBits.Or(CodeHashBfield.EntityFieldBits);
            FieldBits.Or(ClientIdBfield.EntityFieldBits);
            FieldBits.Or(LoginableBfield.EntityFieldBits);
            FieldBits.Or(RedirectUriBfield.EntityFieldBits);
            FieldBits.Or(CodeChallengeBfield.EntityFieldBits);
            FieldBits.Or(ScopeBfield.EntityFieldBits);
            FieldBits.Or(CreatedAtBfield.EntityFieldBits);
            FieldBits.Or(ExpiresAtBfield.EntityFieldBits);
            FieldBits.Or(UsedBfield.EntityFieldBits);
            FieldBits = FieldBits.AsReadOnly();
        }
    }
}
