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
