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
    [EntityResponderExtension(HasId = NullableBoolean.True, IsTable = NullableBoolean.True)]
    [XmlSerializable]
    [GuidAttribute("a65d8a03-3f24-4061-abcb-92500ff71c45")] //038a5da6243f6140abcb92500ff71c45
    public sealed class IslandEdataResponderExtension : WebFormResponderExtension, IBentityResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public IslandEdataResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Bentity Bentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool EnableDataIsland
        {
            get => true;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Bentity = runningContext.Service<IBentityService>().Get(EntityName);
            DisplayName.AddCandidate(Bentity.DisplayName);
        }
    }
}