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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
[ControlTag(ControlTag.Other)]
[XmlSerializable]
[GuidAttribute("0b80a103-576d-418d-8949-708a810fab78")] //03a1800b6d578d418949708a810fab78
public sealed class InbuiltJs: Control
{
    /// <summary>
    /// 
    /// </summary>
    public InbuiltJs()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="js"></param>
    public InbuiltJs(string js)
    {
        Js = js;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlElement(true)]
    public string Js
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();
        if (!string.IsNullOrEmpty(Js))
        {
            Script.RegisterBeforeJs(Js);
        }
    }
}
