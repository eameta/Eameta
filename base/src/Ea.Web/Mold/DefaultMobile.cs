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

using System.Runtime.InteropServices;
using Ea.Authorization;
using Ea.Web.Authorization;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 首页（移动设备）
    /// </summary>
    [Presence]
    [ModuleCheckSkip]
    [XmlSerializable]
    [PageType(PageType.Mdi, FormType.None, PageStyle = PageStyle.None)]
    [ResponderExtension(typeof (DefaultMobileResponderExtension), Category = ResponderCategory.Other)]
    [GuidAttribute("b0499f03-687e-456e-858f-cf5569d672aa")] //039f49b07e686e45858fcf5569d672aa
    public sealed class DefaultMobile : AbstractDesignablePageControl<DefaultMobileResponderExtension>
    {
    }
}