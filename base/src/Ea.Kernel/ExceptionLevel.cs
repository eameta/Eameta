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
    /// 异常类型
    /// </summary>
    public enum ExceptionLevel
    {
        /// <summary>
        /// 非法输入（用于提示纠正不正确数据）
        /// </summary>
        Invalid = 10,
        /// <summary>
        /// 警告（发生了可以纠正的错误，可能导致部分功能不正常）
        /// </summary>
        Warn = 20,
        /// <summary>
        /// 错误（可能导致局部故障）
        /// </summary>
        Error = 30,
        /// <summary>
        /// 致命（可能造成全局故障）
        /// </summary>
        Fatal = 40
    }
}
