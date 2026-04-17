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
    /// 功能初始化应实现的接口
    /// </summary>
    public interface IFunctionInitialization
    {
        /// <summary>
        /// 是否需要执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        bool IsAvailiable(IRunningContext runningContext);

        /// <summary>
        /// 执行初始化动作
        /// </summary>
        /// <param name="runningContext"></param>
        void Execute(IRunningContext runningContext);
    }
}
