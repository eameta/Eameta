using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IEdataSheetDynamicPresenceListener
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentityAppearanceSheetItem"></param>
        /// <param name="formGroup"></param>
        void OnFormGroupCreated(IRunningContext runningContext, BentityAppearanceSheetItem bentityAppearanceSheetItem, FormGroup formGroup);
    }
}
