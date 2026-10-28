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
using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 模块组服务
    /// </summary>
    public interface IModuleGroupService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        ModuleGroup Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="moduleGroup"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out ModuleGroup moduleGroup);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="displayName"></param>
        /// <param name="moduleGroup"></param>
        /// <returns></returns>
        bool TryFind(IRunningContext runningContext, string displayName, out ModuleGroup moduleGroup);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        ICollection<ModuleGroup> Groups { get; }
    }
}
