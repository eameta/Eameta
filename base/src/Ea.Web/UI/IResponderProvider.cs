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

using Ea.Web.Responsive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 响应者提供器接口
    /// </summary>
    public interface IResponderProvider
    {
        /// <summary>
        /// 是否符合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="mold"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, ResponderMold mold);

        /// <summary>
        /// 是否符合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responder"></param>
        /// <param name="arg"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, Responder responder, string arg);
    }
}
