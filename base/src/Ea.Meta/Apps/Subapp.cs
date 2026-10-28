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
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Apps;

/// <summary>
/// 子应用基类
/// </summary>
[GuidAttribute("6922a303-3670-42e3-b4ea-68fe0c01a964")] //03a322697036e342b4ea68fe0c01a964
public abstract class Subapp: PrimaryMetaModelWithDisplayNameCombIdentified
{
    /// <summary>
    /// 
    /// </summary>
    internal const string META_PATH_ROOT = @"Apps";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    internal void InternalInitialize(IRunningContext runningContext)
    {
        Initialize(runningContext);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override string BuildMetaPath()
    {
        return MetaUtil.Combine(META_PATH_ROOT, Plain.Serialize(Id));
    }
}
