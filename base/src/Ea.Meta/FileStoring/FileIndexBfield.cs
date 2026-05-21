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
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.FileStoring;

/// <summary>
/// 
/// </summary>
[Bfield(BfieldCategory.Other)]
[ViewCreation(typeof(CombType))]
[XmlSerializable]
[GuidAttribute("9b9da003-1503-4351-971c-e7258ab06060")] //03a09d9b03155143971ce7258ab06060
public sealed class FileIndexBfield : AbstractCombBfield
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
        Comb fileIndexId = data.GetComb(EntityFieldName);
        return Path.Combine(FileIndex.GetRelativeDirectory(fileIndexId), $"..{fileIndexId.ToString()[..16]}");
    }
}
