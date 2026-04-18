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

namespace Ea.Acting
{
    /// <summary>
    /// 动作接口，封装用户数据、操作等，用于执行
    /// </summary>
    public interface IAct
    {
        /// <summary>
        /// 预验证（本步骤不是必要的，不能改变数据，用于在执行前检查数据等，避免提交后检查导致的回滚开销）
        /// </summary>
        /// <param name="runningContext"></param>
        void Precheck(IRunningContext runningContext);

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="runningContext"></param>
        void Execute(IRunningContext runningContext);
    }
}
