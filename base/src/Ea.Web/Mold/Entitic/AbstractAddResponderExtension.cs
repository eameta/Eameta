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
    public abstract class AbstractAddResponderExtension : MutateOperationResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        protected AbstractAddResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="moldType"></param>
        /// <param name="bentity"></param>
        /// <param name="addOperation"></param>
        /// <param name="responderId"></param>
        public AbstractAddResponderExtension(Kernel kernel, Type moldType, Bentity bentity, AddOperation addOperation, Comb responderId)
            : base(kernel, moldType, bentity, addOperation, responderId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public AddOperation AddOperation
        {
            get { return (AddOperation)BentityOperation; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override sealed bool EnableDataIsland
        {
            get => true;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(1)]
        public override int FocusOrdinal
        {
            get;
            set;
        } = 1;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            if (BentityOperation.IsDefault(runningContext))
            {
                DisplayName.AddCandidate(new FormatMultilingualText(new ObjectMultilingualText(UsualTextTemplate.Add0), Bentity.DisplayName));
            }
            else
            {
                DisplayName.AddCandidate(BentityOperation.FullDisplayName);
            }
        }
    }
}