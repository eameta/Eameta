using System;
using System.Collections.Generic;
using System.Text;
using Ea.Design;
using Ea.Globalization;
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractPresenceProvider : IPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        MatchLevel IPresenceProvider.Match(IRunningContext runningContext, Control root)
        {
            return Match(runningContext, root);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected abstract MatchLevel Match(IRunningContext runningContext, Control root);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        void IPresenceProvider.Create(IRunningContext runningContext, Control root)
        {
            Create(runningContext, root);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected abstract void Create(IRunningContext runningContext, Control root);
    }
}
