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
    /// 内核错误类型
    /// </summary>
    public enum KernelErrorType
    {
        /// <summary>
        /// 无错误
        /// </summary>
        None,
        /// <summary>
        /// 数据库连接为空（没有设置数据库连接）
        /// </summary>
        DbConnNull = 0x1,
        /// <summary>
        /// 数据库连接异常（如：连接超时）
        /// </summary>
        DbConnFail = 0x2,
        /// <summary>
        /// 其他问题
        /// </summary>
        Other = 0x4
    }
}
