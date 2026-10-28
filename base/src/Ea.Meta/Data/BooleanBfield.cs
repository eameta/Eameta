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
using Ea.Expressive;
using Ea.Globalization;
using Ea.UI;
using Ea.Xml;

namespace Ea.Data;

/// <summary>
/// 
/// </summary>
[ViewCreation(typeof(BooleanType))]
[Bfield(BfieldCategory.Normal)]
[XmlSerializable]
[BfieldDataTypes(typeof(BooleanType))]
[GuidAttribute("d1d57403-9418-40db-b196-6a564e449908")] //0374d5d11894db40b1966a564e449908
public sealed class BooleanBfield : AbstractBooleanBfield
{
}
