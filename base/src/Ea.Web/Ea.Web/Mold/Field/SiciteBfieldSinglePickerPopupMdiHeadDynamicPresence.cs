using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("a0d77403-355e-49fb-a9bb-1821a95c823b")] //0374d7a05e35fb49a9bb1821a95c823b
    public sealed class SiciteBfieldSinglePickerPopupMdiHeadDynamicPresence : AbstractDynamicPresence<MdiHead>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, MdiHead current)
        {
            current.AddCss(MdiHeadCssName.Default);
        }
    }
}
