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

using Ea.Operational;
using Ea.Web.Css;
using Ea.Web.Responsive;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IJavascriptMetaLangService), typeof(IResponderCacheService), typeof(IBentityService), typeof(IOperationService),
        typeof(IMetaCssItemService), typeof(IResponderCacheService))]
    sealed class JavascriptMetaLangService : AbstractJavascriptLangService, IJavascriptMetaLangService
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string VariableName
        {
            get { return "$$Eam"; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override ICollection<IJavascriptLangProvider> GetProviders(IRunningContext runningContext)
        {
            return JavascriptNamedObjectFinder.GetFinder(runningContext.Kernel).GetMetaLangs();
        }
    }
}
