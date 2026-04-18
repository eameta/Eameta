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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 简单搜索面板
    /// </summary>
    [ControlTag(ControlTag.Query)]
    [Children(typeof(AbstractQueryItemControl), true)]
    [XmlSerializable]
    [GuidAttribute("cb768203-1651-45b2-84cf-f72cae856c72")] //038276cb5116b24584cff72cae856c72
    public sealed class SimpleQueryPanel : AbstractQueryPanel
    {
    }
}
