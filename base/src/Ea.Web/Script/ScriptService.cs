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

using Ea.Text;
using Ea.Web.Css;
using Ea.Web.Resource;
using Ea.Web.Responsive;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IScriptService), typeof(IMetaCssItemService), typeof(IResponderCacheService))]
    sealed class ScriptService : AbstractService, IScriptService
    {
        private GlobalScript globalScript;

        /// <summary>
        /// 
        /// </summary>
        public GlobalScript GlobalScript
        {
            get { return globalScript; }
        }

        /// <summary>
        /// 
        /// </summary>
        [Obsolete]
        public string MinimumJavascript
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;

            globalScript = new GlobalScript(runningContext, ScriptResourceManager.GetInstance(runningContext));

            string minimumJavascript = WebResourceManager.GetInstance(kernel).MinimumJavascript.InternalReadString(runningContext);
            try
            {
                MinimumJavascript = JsMin.Minify(minimumJavascript);
            }
            catch (Exception ex)
            {
                Logger.Error("Fail to minify minimum javascript.", ex);
            }
        }
    }
}
