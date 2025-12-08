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
    [GuidAttribute("4b747703-6087-460f-a38c-84059a928430")] //0377744b87600f46a38c84059a928430
    public sealed class SinglePickerPopupResponderExtension : WebFormResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public SinglePickerPopupResponderExtension()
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
