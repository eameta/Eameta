using System;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [OperationResponderExtension(typeof(QueryOperation))]
    [EntityResponderExtension(HasId = NullableBoolean.True)]
    [XmlSerializable]
    [GuidAttribute("dcd67103-cbde-4fc7-96ff-12b8bde94326")] //0371d6dcdecbc74f96ff12b8bde94326
    public sealed class BentitySinglePickerPopupResponderExtension : BentityOperationResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public BentitySinglePickerPopupResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="operation"></param>
        /// <param name="responderId"></param>
        public BentitySinglePickerPopupResponderExtension(IRunningContext runningContext, Bentity bentity, BentityOperation operation, Comb responderId)
            : base(runningContext.Kernel, typeof(BentitySinglePickerPopup), bentity.Entity, operation, responderId)
        {
            PageStyle = PageStyle.FluidHeight100R;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            DisplayName.AddCandidate(new FormatMultilingualText(UsualTextTemplate.SingleSelect0, Bentity.DisplayName));
        }
    }
}