using System;
using System.Collections.Generic;
using System.Text;
using Ea.Design;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DefaultPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is Default ? MatchLevel.BestMatch : MatchLevel.NoMatch;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected override void Create(IRunningContext runningContext, Control root)
        {
            root.Controls.Clear();
        }
    }
}
