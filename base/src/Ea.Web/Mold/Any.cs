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
using System.Text;
using System.Runtime.InteropServices;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 自由页面
    /// </summary>
    [Presence]
    [XmlSerializable]
    [MultipleResponder]
    [ResponderExtension(typeof(AnyResponderExtension), Category = ResponderCategory.Other)]
    [GuidAttribute("bbd37403-8623-4e5f-b904-7fe6c69fce25")] //0374d3bb23865f4eb9047fe6c69fce25
    public sealed class Any : AbstractDesignablePageControl<AnyResponderExtension>
    {
    }
}
