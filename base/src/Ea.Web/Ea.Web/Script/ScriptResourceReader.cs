using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Ea.Web.Resource;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ScriptResourceReader : AbstractResourceTextReader
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        protected override string ReadString(IRunningContext runningContext, WebResource webResource)
        {
            return ScriptResourceManager.GetInstance(runningContext).Get(webResource.ResourceName).GetContent(runningContext);
        }
    }
}
