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
using System.CodeDom;
using System.Runtime.InteropServices;
using Ea.Acting;
using Ea.Data;
using Ea.Data.Island;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Web.Data.Operational;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [MultipleResponder]
    [XmlSerializable]
    [ResponderExtension(typeof (AddResponderExtension), Category = ResponderCategory.Bentity)]
    [GuidAttribute("aed37403-7faf-43fe-a734-fcc27196d0fb")] //0374d3aeaf7ffe43a734fcc27196d0fb
    public sealed class Add : AbstractAdd<AddResponderExtension>
    {
    }
}