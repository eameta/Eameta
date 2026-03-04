using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Authorization;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("efd67403-9b7d-4822-a0d2-e56d1ee097aa")] //0374d6ef7d9b2248a0d2e56d1ee097aa
    sealed class SelectRoleHeadDynamicPresence: AbstractDynamicPresence<MdiHead>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="control"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control control, MdiHead root)
        {
            root.AddCss(MdiHeadCssName.Default);
        }
    }
}
