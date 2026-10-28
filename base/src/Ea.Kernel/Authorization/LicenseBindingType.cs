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

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public enum LicenseBindingType
    {
        /// <summary>
        /// 有时限（不绑定硬件，但有时间限制）
        /// </summary>
        Evaluation,
        /// <summary>
        /// 绑定机器（如网卡）
        /// </summary>
        Machine,
        /// <summary>
        /// 绑定外部硬件（如加密狗）
        /// </summary>
        ExternalHardware,
        /// <summary>
        /// 绑定数据架构
        /// </summary>
        DataSchema,
        /// <summary>
        /// 跳过绑定
        /// </summary>
        Skip
    }
}
