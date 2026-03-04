using System;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [OperationResponderExtension(typeof(QueryOperation))]
    [XmlSerializable]
    [GuidAttribute("1ad77403-a282-4b62-a5da-f5b2b7f8aac5")] //0374d71a82a2624ba5daf5b2b7f8aac5
    public sealed class ListResponderExtension : BentityOperationResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public ListResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="operation"></param>
        /// <param name="responderId"></param>
        public ListResponderExtension(IRunningContext runningContext, Bentity bentity, BentityOperation operation, Comb responderId)
            : base(runningContext.Kernel, typeof(List), bentity.Entity, operation, responderId)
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
            if (BentityOperation.IsDefault(runningContext))
            {
                DisplayName.AddCandidate(Bentity.DisplayName);
            }
            else
            {
                DisplayName.AddCandidate(BentityOperation.FullDisplayName);
            }
        }
    }
}