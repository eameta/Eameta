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
    public abstract class AbstractResourceReader: IResourceReader
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        byte[] IResourceReader.ReadBytes(IRunningContext runningContext, WebResource webResource)
        {
            return ReadBytes(runningContext, webResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        protected abstract byte[] ReadBytes(IRunningContext runningContext, WebResource webResource);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        string IResourceReader.GetStamp(IRunningContext runningContext, WebResource webResource)
        {
            return GetStamp(runningContext, webResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        protected virtual string GetStamp(IRunningContext runningContext, WebResource webResource)
        {
            return HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, ReadBytes(runningContext, webResource));
        }
    }
}
