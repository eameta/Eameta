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
