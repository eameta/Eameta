using Ea.Authorization;
using Ea.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class HttpHandler: IHttpHandler
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly AbstractHttpHandler actualHandler;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="actualHandler"></param>
        internal HttpHandler(AbstractHttpHandler actualHandler)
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
        void IHttpHandler.ProcessRequest(IRunningContext runningContext, HttpContext httpContext)
        {
            Logger.Start(String.Format("{0} {1}", httpContext.Raw.Request.Method, httpContext.Raw.Request.Path), "HttpHandler");
            try
            {
                Principal.SetCurrent(httpContext.User);
                actualHandler.InternalProcessRequest(runningContext, httpContext);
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
