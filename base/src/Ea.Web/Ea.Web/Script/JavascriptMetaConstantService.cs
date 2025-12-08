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