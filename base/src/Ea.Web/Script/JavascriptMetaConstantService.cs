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
using System.Reflection;
using Ea.Data;
using Ea.Operational;
using Ea.Web.Css;
using Ea.Web.Responsive;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IJavascriptMetaConstantService), typeof(IResponderCacheService), typeof(IBentityService), typeof(IOperationService),
        typeof(IMetaCssItemService), typeof(IResponderCacheService))]
    sealed class JavascriptMetaConstantService : AbstractJavascriptConstService, IJavascriptMetaConstantService
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string VariableName
        {
            get { return "$Eam"; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override ICollection<IJavascriptConstantProvider> GetProviders(IRunningContext runningContext)
        {
            if (runningContext.Kernel.Status == KernelStatus.Fatal)
            {
                // 内核发生数据库异常时跳过元数据读取，让系统保持可访问状态
                return new List<IJavascriptConstantProvider>();
            }
            else
            {
                return JavascriptNamedObjectFinder.GetFinder(runningContext.Kernel).GetMetas();
            }
        }
    }
}