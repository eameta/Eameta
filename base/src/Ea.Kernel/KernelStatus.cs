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

namespace Ea
{
    /// <summary>
    /// 内核状态
    /// </summary>
    public enum KernelStatus
    {
        /// <summary>
        /// 初始态（需要进入初始化启动）
        /// </summary>
        Initial,
        /// <summary>
        /// 正常态（不进入初始化启动）
        /// </summary>
        Normal,
        /// <summary>
        /// 异常态（不进入初始化启动，定时尝试恢复）
        /// </summary>
        Error,
        /// <summary>
        /// 致命态（不进入初始化启动，不尝试恢复，需要人工干预）
        /// </summary>
        Fatal
    }
}
