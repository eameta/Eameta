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
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Field;
using Ea.Data.Spec;
using Ea.Xml;

namespace Ea.AI;

/// <summary>
/// 
/// </summary>
[MetaModelRequires(typeof(Bentity), typeof(Entity))]
[BentityDescription(TokenBfield = nameof(NameBfieldName), DeleteFlagBfield = nameof(DisabledBfieldName))]
[XmlSerializable]
[GuidAttribute("d57aa003-b279-4c00-988a-9f445a5cbf1c")] //03a07ad579b2004c988a9f445a5cbf1c
public sealed class AiAccountBentitySpec : BentitySpec
{
    /// <summary>
    /// 名称
    /// </summary>
    public string NameBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 名称
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(50)]
    public TextBfield NameBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 所属组
    /// </summary>
    public string GroupBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 所属组
    /// </summary>
    [XmlIgnore]
    [FieldBfieldDescription]
    public AiAccountGroupBfield GroupBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// Url
    /// </summary>
    public string UrlBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// Url
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(255)]
    public UrlBfield UrlBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 模型
    /// </summary>
    public string ModelBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 模型
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(100)]
    public TextBfield ModelBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// API密钥
    /// </summary>
    public string ApiKeyBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// API密钥
    /// </summary>
    [XmlIgnore]
    [TextBfieldDescription(512)]
    public TextBfield ApiKeyBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 停用
    /// </summary>
    public string DisabledBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 停用
    /// </summary>
    [XmlIgnore]
    [BooleanBfieldDescription]
    public BooleanBfield DisabledBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public EntityFieldBits ListenFields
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

        if (IsEmpty)
        {
            return;
        }

        // 侦听字段
        EntityFieldBits fields = new EntityFieldBits(Bentity.Entity);
        fields.Set(GroupBfield.EntityFields, true);
        fields.Set(UrlBfield.EntityFields, true);
        fields.Set(ModelBfield.EntityFields, true);
        fields.Set(ApiKeyBfield.EntityFields, true);
        ListenFields = fields.AsReadOnly();
    }
}

