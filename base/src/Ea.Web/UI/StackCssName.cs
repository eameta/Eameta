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
using System.Runtime.InteropServices;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 堆叠
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
    [GuidAttribute("1e55bb12-56fb-5dfc-a51f-fdec827dd54a")] //12bb551efb56fc5da51ffdec827dd54a
    public enum StackCssName
    {
        /// <summary>
        /// 水平堆叠
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "hstack")]
        HStack,
        /// <summary>
        /// 垂直堆叠
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "vstack")]
        VStack
    }
}
