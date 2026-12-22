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
    /// 模态窗口返回动作（返回是指回退到尽头再回退，或页面发生过任何请求后关闭窗口）
    /// </summary>
    public enum ModalReturnAction
    {
        /// <summary>
        /// 无动作
        /// </summary>
        None,
        /// <summary>
        /// 刷新调用者：
        /// 按钮返回（回退到尽头再回退）时执行；页面发生过任何请求（回发、刷新、跳转等）后
        /// 关闭窗口（X 按钮、ESC、页面主动调用 closeModal）时同样执行。
        /// </summary>
        RefreshOpener
    }
}
