using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Ea.Web.Css;
using Ea.Web.Resource;
using Ea.Web.Responsive;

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
