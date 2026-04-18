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
    /// 按钮后续动作
    /// </summary>
    public enum ButtonFollowupAction
    {
        /// <summary>
        /// 继承上下文设置
        /// </summary>
        Inherit,
        /// <summary>
        /// 无
        /// </summary>
        None,
        /// <summary>
        /// 返回
        /// </summary>
        Return,
        /// <summary>
        /// 重置（按最初方式重新进入本页，目前简化处理为Get方式重入）
        /// </summary>
        Reset,
        /// <summary>
        /// 本页跳转
        /// </summary>
        Jump,
        /// <summary>
        /// 重载本页（按当前方式重新进入本页）
        /// </summary>
        Reload
    }
}
