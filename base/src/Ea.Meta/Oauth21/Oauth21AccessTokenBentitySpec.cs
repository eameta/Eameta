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
/// OAuth 2.1 访问令牌规格。
/// <para>
/// 访问令牌是不透明随机串，只保存 SHA-256 摘要（明文只在签发响应中出现一次）。
/// <see cref="IdentityIdBfield"/> 指向平台会话（<c>McpClient</c> 名下那条 Identity），
/// 平台会话失效时按 <see cref="LoginableBfield"/> 批量吊销。
/// </para>
/// </summary>
[MetaModelRequires(typeof(Bentity))]
[XmlSerializable]
[GuidAttribute("8c4f3b60-4d5e-4f70-ab12-3c4d5e6f7003")] //603b4f8c5e4d704fab123c4d5e6f7003
public sealed class Oauth21AccessTokenBentitySpec : BentitySpec
{
    /// <summary>
    /// 访问令牌摘要（SHA-256 十六进制小写）
    /// </summary>
    public string TokenHashBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 访问令牌摘要（SHA-256 十六进制小写）
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(64)]
    public TextBfield TokenHashBfield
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
    /// 平台会话标识（Identity.Id）
    /// </summary>
    public string IdentityIdBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 平台会话标识（Identity.Id）
    /// </summary>
    [XmlIgnore]
    [FieldBfieldDescription(IsEmptiable = false)]
    public CombBfield IdentityIdBfield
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
    /// 已吊销
    /// </summary>
    public string RevokedBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 已吊销
    /// </summary>
    [XmlIgnore]
    [BooleanBfieldDescription]
    public BooleanBfield RevokedBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 吊销原因
    /// </summary>
    public string RevokedReasonBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 吊销原因
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(200)]
    public TextBfield RevokedReasonBfield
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
            FieldBits.Or(TokenHashBfield.EntityFieldBits);
            FieldBits.Or(ClientIdBfield.EntityFieldBits);
            FieldBits.Or(LoginableBfield.EntityFieldBits);
            FieldBits.Or(IdentityIdBfield.EntityFieldBits);
            FieldBits.Or(ScopeBfield.EntityFieldBits);
            FieldBits.Or(CreatedAtBfield.EntityFieldBits);
            FieldBits.Or(ExpiresAtBfield.EntityFieldBits);
            FieldBits.Or(RevokedBfield.EntityFieldBits);
            FieldBits.Or(RevokedReasonBfield.EntityFieldBits);
            FieldBits = FieldBits.AsReadOnly();
        }
    }
}
