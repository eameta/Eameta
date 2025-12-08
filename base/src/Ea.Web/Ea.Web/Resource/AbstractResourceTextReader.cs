using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Ea.Security;

namespace Ea.Web.Resource
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractResourceTextReader : AbstractResourceReader, IResourceTextReader
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        protected override byte[] ReadBytes(IRunningContext runningContext, WebResource webResource)
        {
            return webResource.Encoding.GetBytes(ReadString(runningContext, webResource));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        string IResourceTextReader.ReadString(IRunningContext runningContext, WebResource webResource)
        {
            return ReadString(runningContext, webResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        protected abstract string ReadString(IRunningContext runningContext, WebResource webResource);
    }
}
