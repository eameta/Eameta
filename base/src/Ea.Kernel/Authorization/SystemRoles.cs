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

namespace Ea.Authorization
{
    /// <summary>
    /// 系统角色
    /// </summary>
    [Flags]
    public enum SystemRoles
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 所有人
        /// </summary>
        Everyone = 0x1,
        /// <summary>
        /// 访客组
        /// </summary>
        Guests = 0x2,
        /// <summary>
        /// 管理员组
        /// </summary>
        Administrators = 0x4,
        /// <summary>
        /// 超级管理员组
        /// </summary>
        SuperAdministrators = 0x8,
        /// <summary>
        /// 设计者组
        /// </summary>
        Designers = 0x10,
        /// <summary>
        /// 诊断者组
        /// </summary>
        Diagnosticians = 0x20,
        /// <summary>
        /// 全部
        /// </summary>
        All = Everyone | Guests | Administrators | SuperAdministrators | Designers | Diagnosticians
    }
}
