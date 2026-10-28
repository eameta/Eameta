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
using Ea.UI;
using Ea.Xml;

namespace Ea.Data;

/// <summary>
/// 多选元枚举
/// </summary>
[Bfield(BfieldCategory.Child)]
[XmlSerializable]
[GuidAttribute("c6f2a103-198b-46d4-a9e3-c9cd15e493b3")] //03a1f2c68b19d446a9e3c9cd15e493b3
public sealed class MultiMetaEnumBfield : AbstractSimpleChildBfield
{
    /// <summary>
    /// 元枚举字段名（在子表上）
    /// </summary>
    public string MetaEnumBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public MetaEnumBfield MetaEnumBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="configurator"></param>
    public override void PostInitialize(IRunningContext runningContext, BentityConfigurator configurator)
    {
        base.PostInitialize(runningContext, configurator);
        MetaEnumBfield = ChildBentity.Fields.Get<MetaEnumBfield>(MetaEnumBfieldName);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="data"></param>
    /// <param name="formatString"></param>
    /// <returns></returns>
    protected override string InnerFormat(IRunningContext runningContext, Edata data, string formatString)
    {
        List<Edata> subtables = EntityChild.NegativeJoinSequence.Inquiry(runningContext.Actuator<IDao>(), data, null);
        return CUtil.Join(subtables, Formatter.COMMA_SPACE, d => MetaEnumBfield.Format(runningContext, d, formatString));
    }
}
