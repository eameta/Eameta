using System;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Globalization;
using Ea.Xml;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d4f59303-6c54-40d3-b541-300f0ae34172")] //0393f5d4546cd340b541300f0ae34172
    public sealed class MultiSiciteBfieldMultiplePickerPopupResponderExtension : AbstractBfieldResponderExtension<MultiSiciteBfieldMultiplePickerPopup, MultiSiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public MultiSiciteBfieldMultiplePickerPopupResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="bfield"></param>
        /// <param name="responderId"></param>
        public MultiSiciteBfieldMultiplePickerPopupResponderExtension(Kernel kernel, MultiSiciteBfield bfield, Comb responderId): base(kernel, bfield, responderId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            DisplayName.AddCandidate(new FormatMultilingualText(UsualTextTemplate.MultipleSelect0, Bfield.DisplayName));
        }
    }
}