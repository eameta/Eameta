using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Ea.Web.Resource;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CssResourceReader : AbstractResourceTextReader
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        protected override string ReadString(IRunningContext runningContext, WebResource webResource)
        {
            return CssResourceManager.GetInstance(runningContext).InternalGet(webResource.ResourceName).GetContent(runningContext, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        protected override string GetStamp(IRunningContext runningContext, WebResource webResource)
        {
            return CssResourceManager.GetInstance(runningContext).InternalGet(webResource.ResourceName).GetHash(runningContext);
        }
    }
}
