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

using Ea.Authorization;
using Ea.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class AsyncHttpHandler: IAsyncHttpHandler
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly AbstractAsyncHttpHandler actualHandler;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="actualHandler"></param>
        internal AsyncHttpHandler(AbstractAsyncHttpHandler actualHandler)
        {
            Debug.Assert(actualHandler != null);
            this.actualHandler = actualHandler;
        }

        /// <summary>
        /// 
        /// </summary>
        internal Comb DataIslandId
        {
            private get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        async Task IAsyncHttpHandler.ProcessRequestAsync(IRunningContext runningContext, HttpContext httpContext)
        {
            Logger.Start(String.Format("{0} {1}", httpContext.Raw.Request.Method, httpContext.Raw.Request.Path), "HttpHandler");
            try
            {
                Principal.SetCurrent(httpContext.User);
                await actualHandler.InternalProcessRequestAsync(runningContext, httpContext);
            }
            catch (ThreadAbortException ex)
            {
                Logger.Debug("throw ThreadAbortException", ex);
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        bool IHttpHandler.IsReusable
        {
            get { return false; }
        }
    }
}
