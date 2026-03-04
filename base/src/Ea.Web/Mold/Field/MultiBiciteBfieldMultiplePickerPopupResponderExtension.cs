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
    [GuidAttribute("acf09303-0fdd-4877-aa4b-2a3f8e0e8852")] //0393f0acdd0f7748aa4b2a3f8e0e8852
    public sealed class MultiBiciteBfieldMultiplePickerPopupResponderExtension : AbstractBfieldResponderExtension<MultiBiciteBfieldMultiplePickerPopup, MultiBiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public MultiBiciteBfieldMultiplePickerPopupResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="bfield"></param>
        /// <param name="responderId"></param>
        public MultiBiciteBfieldMultiplePickerPopupResponderExtension(Kernel kernel, MultiBiciteBfield bfield, Comb responderId): base(kernel, bfield, responderId)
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