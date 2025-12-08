using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Web.UI;
using Ea.Web.UI.Designable;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(AbstractTextBfield), FilterType = typeof(ControlFilter))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [XmlSerializable]
    [GuidAttribute("fdd67403-f31c-4e22-bdb2-c1845df725bb")] //0374d6fd1cf3224ebdb2c1845df725bb
    public sealed class TextBfieldTextArea: AbstractTextBfieldTextArea<AbstractTextBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        private sealed class ControlFilter : IDataControlFilter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="creationOptions"></param>
            /// <returns></returns>
            public bool IsMatch(IRunningContext runningContext, ControlCreationOptions creationOptions)
            {
                if (creationOptions.Bfield is TextBfield bfield)
                {
                    return bfield.IsMultiple && bfield.Formatting == Text.TextFormatting.Plain;
                }
                else if (creationOptions.Bfield is AbstractLongTextBfield longTextBfield)
                {
                    return longTextBfield.Formatting == Text.TextFormatting.Plain;
                }
                return false;
            }
        }
    }
}
