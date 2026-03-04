using System;
using System.Collections.Generic;
using System.Reflection;
using Ea.Json;
using Ea.Logging;
using Ea.Security;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IJavascriptAddinConstantService))]
    sealed class JavascriptAddinConstantService: AbstractJavascriptConstService, IJavascriptAddinConstantService
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string VariableName
        {
            get { return "$Ea"; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override ICollection<IJavascriptConstantProvider> GetProviders(IRunningContext runningContext)
        {
            return JavascriptNamedObjectFinder.GetFinder(runningContext.Kernel).GetAddins();
        }
    }
}
