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

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    public enum ActivityType
    {
        /// <summary>
        /// 发起
        /// </summary>
        Start,
        /// <summary>
        /// 
        /// </summary>
        [Obsolete]
        Join,
        /// <summary>
        /// 
        /// </summary>
        [Obsolete]
        Split,
        /// <summary>
        /// 
        /// </summary>
        [Obsolete]
        ActionSet,
        /// <summary>
        /// 人工
        /// </summary>
        Manual,
        /// <summary>
        /// 前加签
        /// </summary>
        PreManual,
        /// <summary>
        /// 后加签
        /// </summary>
        PostManual,
        /// <summary>
        /// 结束
        /// </summary>
        End
    }
}
