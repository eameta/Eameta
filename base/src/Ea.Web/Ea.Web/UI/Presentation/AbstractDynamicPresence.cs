using Ea.Data;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractDynamicPresence<T>: IDynamicPresence where T: Control
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        protected AbstractDynamicPresence()
        {
            Id = Util.GetTypeFixedId(GetType());
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDisplayName(IRunningContext runningContext)
        {
            return runningContext.Kernel.Resource.GetString(GetType()) ?? GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual Type HostType
        {
            get;
        } = typeof(T);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="host"></param>
        void IDynamicPresence.Load(IRunningContext runningContext, bool designing, Control parent, Control host)
        {
            try
            {
                Load(runningContext, designing, parent, (T)host);
                if (designing)
                {
                    host.IsDesigningControl = true;
                }
            }
            catch(Exception ex)
            {
                Logger.Error(ex);
                if (designing)
                {
                    host.IsDesigningControl = true;
                    host.Register(ex);
                    throw;
                }
                else
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="host"></param>
        protected abstract void Load(IRunningContext runningContext, bool designing, Control parent, T host);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="host"></param>
        /// <returns></returns>
        public ICollection<ValueDisplay<Comb>> GetAllAppearances(IRunningContext runningContext, Control host)
        {
            List<ValueDisplay<Comb>> results = new List<ValueDisplay<Comb>>();
            AddAppearances(runningContext, host, results);
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="host"></param>
        /// <param name="collection"></param>
        protected virtual void AddAppearances(IRunningContext runningContext, Control host, ICollection<ValueDisplay<Comb>> collection)
        {
        }
    }
}
