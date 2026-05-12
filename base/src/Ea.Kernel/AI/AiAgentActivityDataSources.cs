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
using Ea.Data.Source;
using Ea.Meta;
using Ea.Xml;

namespace Ea.AI;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("646ea003-f293-4e8f-8dba-fcf3504fa9f4")] //03a06e6493f28f4e8dbafcf3504fa9f4
public sealed class AiAgentActivityDataSources: DataSources
{
    private AiAgentActivity activity;

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public AiAgentActivity Activity
    {
        get { return activity; }
        internal set
        {
            activity = value;
            SetParentMetaModel(value);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override SecondaryMetaModelPathSegment CreatePathSegment()
    {
        return SecondaryMetaModelPathSegment.Create(nameof(AiAgentActivity.DataSources));
    }

    /// <summary>
    /// 
    /// </summary>
    public override Comb DataResourceOwnerId => Activity == null ? Comb.Empty : Activity.Id;

    /// <summary>
    /// 是否允许多数据源
    /// </summary>
    public override bool EnableMultiple
    {
        get { return Activity?.DataSourcesEnableMultiple ?? true; }
    }
}
