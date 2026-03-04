using System;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("3fd77403-8ece-4dfc-8ba2-4ea42b029fb8")] //0374d73fce8efc4d8ba24ea42b029fb8
    public sealed class SiciteBfieldSinglePickerPopupResponderExtension : AbstractBfieldResponderExtension<SiciteBfieldSinglePickerPopup, AbstractSiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public SiciteBfieldSinglePickerPopupResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="bfield"></param>
        /// <param name="responderId"></param>
        public SiciteBfieldSinglePickerPopupResponderExtension(Kernel kernel, AbstractSiciteBfield bfield, Comb responderId): base(kernel, bfield, responderId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            DisplayName.AddCandidate(new FormatMultilingualText(UsualTextTemplate.SingleSelect0, Bfield.TargetBentity.DisplayName));
        }
    }
}