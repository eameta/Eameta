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

using Ea.Data.Primitive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data;

/// <summary>
/// 
/// </summary>
[Bfield(BfieldCategory.Other)]
[ViewCreation(typeof(CombType))]
[XmlSerializable]
[Guid("529ca003-79d2-43a8-8fff-7d85a1952361")] //03a09c52d279a8438fff7d85a1952361
public sealed class BfieldBfield : AbstractCombBfield
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="data"></param>
    /// <param name="formatString"></param>
    /// <returns></returns>
    protected override string InnerFormat(IRunningContext runningContext, Edata data, string formatString)
    {
        Comb bfieldId = data.GetComb(EntityFieldName);
        if (bfieldId.IsEmpty || !runningContext.Service<IBentityService>().TryGetBfield(bfieldId, out Bfield bfield))
        {
            return runningContext.GetString(UsualText.NotFoundBrackets);
        }
        return bfield.GetFullDisplayName(runningContext);
    }
}
