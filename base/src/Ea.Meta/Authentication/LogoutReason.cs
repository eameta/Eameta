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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication
{
    /// <summary>
    /// 登出理由
    /// </summary>
    public enum LogoutReason
    {
        /// <summary>
        /// 登出
        /// </summary>
        Logout,
        /// <summary>
        /// 强制登出（服务器端注销会话）
        /// </summary>
        LogoutForce,
        /// <summary>
        /// 会话冲突（新会话登入）
        /// </summary>
        SessionConflict,
        /// <summary>
        /// 会话过期（超时无活动）
        /// </summary>
        SessionTimeout
    }
}
