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
    [DataControlDescription(DataControlTargets.Edit, typeof(TextBfield), FilterType = typeof(ControlFilter))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [XmlSerializable]
    [GuidAttribute("fbd67403-b38f-4074-abe7-b334c1304ab6")] //0374d6fb8fb37440abe7b334c1304ab6
    public sealed class TextBfieldInput : AbstractTextBfieldInput<TextBfield>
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
                    return !bfield.IsMultiple;
                }
                return false;
            }
        }

    }
}
