using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("53c47803-c9d7-4a29-a06b-2f186628b6a6")] //0378c453d7c9294aa06b2f186628b6a6
    public sealed class MultipleSinglePickerPopupResponderExtension : WebFormResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public MultipleSinglePickerPopupResponderExtension()
        {
            PageStyle = PageStyle.FluidHeight100R;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected override bool CheckModuleImpl(IRunningContext runningContext, Principal principal, bool silence)
        {
            // 跳过模块权限
            return true;
        }
    }
}
