using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    sealed class FlushButton : HtmlButton
    {
        /// <summary>
        /// 
        /// </summary>
        public FlushButton()
        {
            FollowupAction = ButtonFollowupAction.None;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Content = GetString(UsualText.Refresh);
            AddCss(BtnCssName.Btn, BtnCssName.BtnSecondary);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override void OnPostBackEventRaised(string eventArgument)
        {
            base.OnPostBackEventRaised(eventArgument);
            Log.FlushBuffers();
        }
    }
}
