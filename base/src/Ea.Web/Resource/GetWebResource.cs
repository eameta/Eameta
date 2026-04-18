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

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Resource
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_KEY, typeof(string), true)]
    [GuidAttribute("a2d77403-84a2-40e4-bcfc-fc5fbf28dd6d")] //0374d7a2a284e440bcfcfc5fbf28dd6d
    internal sealed class GetWebResource: AbstractAsyncHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string PARAM_KEY = "k";

        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            string key = Request.Query.GetString(PARAM_KEY);

            WebResource webResource;
            if (!WebResourceManager.GetInstance(RunningContext.Kernel).InternalTryGet(key, out webResource))
            {
                Return404(String.Format("Not found resource with key: {0}.", key));
                return;
            }

            await TransferAsync(RunningContext, HttpContext, webResource, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <param name="webResource"></param>
        /// <param name="enableCache"></param>
        public static async Task TransferAsync(IRunningContext runningContext, HttpContext httpContext, WebResource webResource, bool enableCache)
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
            Stream outputStream = httpContext.Response.AsyncBody;
            await outputStream.WriteAsync(bytes, 0, bytes.Length);
            await outputStream.FlushAsync();
        }
    }
}
