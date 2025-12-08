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
    [GuidAttribute("ced57403-cd77-436f-9996-f322855f0fcf")] //0374d5ce77cd6f439996f322855f0fcf
    public sealed class BiciteBfieldSinglePickerPopupResponderExtension : AbstractBfieldResponderExtension<BiciteBfieldSinglePickerPopup, AbstractBiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public BiciteBfieldSinglePickerPopupResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="bfield"></param>
        /// <param name="responderId"></param>
        public BiciteBfieldSinglePickerPopupResponderExtension(Kernel kernel, AbstractBiciteBfield bfield, Comb responderId): base(kernel, bfield, responderId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            DisplayName.AddCandidate(new FormatMultilingualText(UsualTextTemplate.SingleSelect0, Bfield.DisplayName));
        }
    }
}