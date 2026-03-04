using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 单类型模版布局基类
    /// </summary>
    public abstract class AbstractTemplatePresenceProvider<T>: ITemplatePresenceProvider where T: Control
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Comb id;
        private readonly IList<Type> hostTypes;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractTemplatePresenceProvider()
        {
            id = Util.GetTypeFixedId(GetType());
            hostTypes = new List<Type> { typeof(T) }.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get { return id; }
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
        public virtual ICollection<Type> HostTypes
        {
            get { return hostTypes; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parent"></param>
        /// <param name="host"></param>
        void ITemplatePresenceProvider.Load(IRunningContext runningContext, Control parent, Control host)
        {
            try
            {
                Load(runningContext, parent, (T)host);
            }
            catch(Exception ex)
            {
                Logger.Error(ex);
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parent"></param>
        /// <param name="host"></param>
        protected abstract void Load(IRunningContext runningContext, Control parent, T host);
    }
}
