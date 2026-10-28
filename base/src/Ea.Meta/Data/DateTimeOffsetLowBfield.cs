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
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Data;

/// <summary>
/// 
/// </summary>
[ViewCreation(typeof(DateTimeOffsetType))]
[Bfield(BfieldCategory.Other)]
[XmlSerializable]
[GuidAttribute("02e2a203-710d-4a4e-bb8a-d1ca68326ffd")] //03a2e2020d714e4abb8ad1ca68326ffd
public sealed class DateTimeOffsetLowBfield : AbstractDateTimeOffsetLowBfield
{
}
