using Ea.Diagnostics;
using Ea.Logging;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractJob : IJob
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        Task IJob.Execute(IJobExecutionContext context)
        {
            Comb traceId = TraceIdManager.Instance.Next();
            try
            {
                LogContext.Current.TraceId = traceId;
                LogContext.Current.SpanId = SpanIdManager.Instance.Next();

                Execute(context);
            }
            catch(Exception ex)
            {
                Logger.Error($"Fail to execute schedule job {GetType()}(TraceId={traceId}).", ex);
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        protected abstract void Execute(IJobExecutionContext context);
    }
}
