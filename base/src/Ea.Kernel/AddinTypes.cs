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
    /// 插件类型
    /// </summary>
    [Flags]
    public enum AddinTypes
    {
        /// <summary>
        /// 无类型
        /// </summary>
        None = 0,
        /// <summary>
        /// 设计类插件
        /// </summary>
        Design = 0x1,
        /// <summary>
        /// 测试类插件
        /// </summary>
        Test = 0x2,
        /// <summary>
        /// 调试类插件（启用调试时会自动加载）
        /// </summary>
        Debug = 0x04,
        /// <summary>
        /// WEB类插件
        /// </summary>
        Web = 0x08,
        /// <summary>
        /// 窗体类插件
        /// </summary>
        WinForm = 0x10,
        /// <summary>
        /// 全部
        /// </summary>
        All = Design | Test | Debug | Web | WinForm
    }
}
