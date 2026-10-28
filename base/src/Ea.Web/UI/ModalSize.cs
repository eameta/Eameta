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

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public enum ModalSize
    {
        /// <summary>
        /// 大
        /// </summary>
        Large,
        /// <summary>
        /// 中（缺省）
        /// </summary>
        Middle,
        /// <summary>
        /// 小
        /// </summary>
        Small,
        /// <summary>
        /// 窄版大窗口大（高度 90%，宽度 60%）
        /// </summary>
        NarrowLarge,
        /// <summary>
        /// 加大
        /// </summary>
        ExtraLarge,
        /// <summary>
        /// 铺满（仅留少量空隙）
        /// </summary>
        Full,
        /// <summary>
        /// 顶部滑出
        /// </summary>
        OffcanvasTop,
        /// <summary>
        /// 底部滑出
        /// </summary>
        OffcanvasBottom,
        /// <summary>
        /// 左边滑出
        /// </summary>
        OffcanvasLeft,
        /// <summary>
        /// 右边滑出
        /// </summary>
        OffcanvasRight,
        /// <summary>
        /// 自定义
        /// </summary>
        Customized
    }
}
