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

using Ea;
using Ea.AI;
using Ea.Data;
using Ea.Data.Interactive;
using Ea.Json;
using Ea.Net;
using Ea.Web.Configuration;
using Ea.Web.Data.Field;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.AI;

/// <summary>
/// 
/// </summary>
[DataControlDescription(DataControlTargets.Edit, typeof(AiAccountGroupBfield), IsDefault = true)]
[ControlTag(ControlTag.Field, nameof(BfieldControlTag.Other))]
[XmlSerializable]
[Guid("f0dea203-bded-4ea5-990a-a27525d901a1")] //03a2def0edbda54e990aa27525d901a1
public sealed class AiAccountGroupBfieldSelect : AbstractBfieldSelect<Comb, AiAccountGroupBfield>
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runtimeAccess"></param>
    protected override void PreRenderWhenReadWrite(BfieldRuntimeAccess runtimeAccess)
    {
        base.PreRenderWhenReadWrite(runtimeAccess);

        Edata data = GetEdata(DataContext);

        foreach(AiAccountGroup item in Service<IAiAccountGroupService>().GetAll())
        {
            AddOption(item.DisplayName.Get(RunningContext), item.Id);
        }
        InitialValue = data.GetComb(Bfield.EntityFieldName);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="prodromal"></param>
    protected override void CollectControl(bool prodromal)
    {
        Edata data = GetEdata(DataContext);
        if (TryGetPostBackValue(out Comb value))
        {
            SetValue(data, value);
        }
        else
        {
            SetNonselectValue(data);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="data"></param>
    /// <param name="value"></param>
    protected override void SetValue(Edata data, Comb value)
    {
        data[Bfield.EntityFieldName] = value;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="data"></param>
    protected override void SetNonselectValue(Edata data)
    {
        if (Bfield.IsEmptiable)
        {
            Bfield.Empty(data);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
    {
        base.Initialize4NewDesigningImpl(runningContext);

        EnhancePluginEnable = true;
        SortEnable = true;
    }
}
