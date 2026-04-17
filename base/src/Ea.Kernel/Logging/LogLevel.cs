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

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// 全部关闭
        /// </summary>
// ReSharper disable InconsistentNaming
        OFF = 255,
// ReSharper restore InconsistentNaming
        /// <summary>
        /// 致命
        /// </summary>
// ReSharper disable InconsistentNaming
        FATAL = 5,
// ReSharper restore InconsistentNaming
        /// <summary>
        /// 错误
        /// </summary>
// ReSharper disable InconsistentNaming
        ERROR = 4,
// ReSharper restore InconsistentNaming
        /// <summary>
        /// 警告
        /// </summary>
// ReSharper disable InconsistentNaming
        WARN = 3,
// ReSharper restore InconsistentNaming
        /// <summary>
        /// 信息
        /// </summary>
// ReSharper disable InconsistentNaming
        INFO = 2,
// ReSharper restore InconsistentNaming
        /// <summary>
        /// 调试
        /// </summary>
// ReSharper disable InconsistentNaming
        DEBUG = 1,
// ReSharper restore InconsistentNaming
        /// <summary>
        /// 全部打开
        /// </summary>
// ReSharper disable InconsistentNaming
        ALL = 0
// ReSharper restore InconsistentNaming
    }
}
