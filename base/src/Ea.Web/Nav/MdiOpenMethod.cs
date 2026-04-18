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

namespace Ea.Web.Nav
{
    /// <summary>
    /// MDI页面打开方式
    /// </summary>
    public enum MdiOpenMethod
    {
        /// <summary>
        /// 新建
        /// </summary>
        New,
        /// <summary>
        /// 激活或新建（先尝试激活目标窗口，如果没有或已经是当前窗口，则新建）
        /// </summary>
        ActiveNew,
        /// <summary>
        /// 激活（尝试激活目标窗口，没有则忽略）
        /// </summary>
        Active,
        /// <summary>
        /// 单例
        /// </summary>
        Singleton
    }
}
