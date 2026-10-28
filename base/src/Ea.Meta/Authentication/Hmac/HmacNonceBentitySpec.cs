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
    [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Max, IsEmptiable = false)]
    public DateTimeOffsetHighBfield CreatingAtBfield
    {
        get;
        private set;
    }
}
