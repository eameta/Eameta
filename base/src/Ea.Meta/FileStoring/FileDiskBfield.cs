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

using Ea.Data;
using Ea.Data.Primitive;
using Ea.FileStoring;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.FileStoring;

/// <summary>
/// 
/// </summary>
[Bfield(BfieldCategory.Other)]
[ViewCreation(typeof(Int32Type))]
[XmlSerializable]
[GuidAttribute("b79da003-88a4-447e-b104-ac7b0afbb2e1")] //03a09db7a4887e44b104ac7b0afbb2e1
public sealed class FileDiskBfield : AbstractInt32Bfield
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
        int fileDiskKey = data.GetInt32(EntityFieldName);
        return runningContext.Service<IFileDiskService>().Get(fileDiskKey).DisplayName.Get(runningContext);
    }
}
