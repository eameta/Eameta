using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Resource
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_KEY, typeof(string), true)]
    [GuidAttribute("a2d77403-84a2-40e4-bcfc-fc5fbf28dd6d")] //0374d7a2a284e440bcfcfc5fbf28dd6d
    internal sealed class GetWebResource: AbstractHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string PARAM_KEY = "k";

        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            string key = Request.Query.GetString(PARAM_KEY);

            WebResource webResource;
            if (!WebResourceManager.GetInstance(RunningContext.Kernel).InternalTryGet(key, out webResource))
            {
                Return404(String.Format("Not found resource with key: {0}.", key));
                return;
            }

            Transfer(RunningContext, HttpContext, webResource, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <param name="webResource"></param>
        /// <param name="enableCache"></param>
        public static void Transfer(IRunningContext runningContext, HttpContext httpContext, WebResource webResource, bool enableCache)
        {
            byte[] bytes = webResource.InternalReadBytes(runningContext);
            if (bytes == null)
            {
                Return404(httpContext, $"Not found resource with name: {webResource.ResourceName}.");
                return;
            }

            HttpResponse response = httpContext.Response;

            string resourceHash = webResource.InternalGetHash(runningContext);
            if (EnableETag(httpContext, resourceHash))
            {
                return;
            }

            response.ContentType = $"{webResource.ContentType}; charset=utf-8";
            response.EnableCache(enableCache);
            Stream outputStream = httpContext.Response.Body;
            outputStream.Write(bytes, 0, bytes.Length);
            outputStream.Flush();
        }
    }
}
