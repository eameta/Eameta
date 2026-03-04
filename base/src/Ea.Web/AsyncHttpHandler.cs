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
