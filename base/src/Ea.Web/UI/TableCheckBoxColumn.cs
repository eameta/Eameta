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

using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Ea.Web.UI;

/// <summary>
/// 表选择列
/// </summary>
[XmlSerializable]
[SpecialParent(typeof(Table), false)]
[ControlTag(ControlTag.Repeatable)]
[GuidAttribute("32768a03-ecc7-45c3-b8d4-f601f9fbd48a")] //038a7632c7ecc345b8d4f601f9fbd48a
public class TableCheckBoxColumn: TableColumn
{
    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override string EntityName { get => base.EntityName; set => base.EntityName = value; }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override string BfieldName { get => base.BfieldName; set => base.BfieldName = value; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
    {
        base.Initialize4NewDesigningImpl(runningContext);
        SetDynamicPresence(Util.GetTypeFixedId(typeof(TableCheckBoxColumnDynamicPresence)));
    }
}
