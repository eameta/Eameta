using System.Runtime.InteropServices;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 母版页控件
    /// </summary>
    [Presence]
    [XmlSerializable]
    [Children]
    [SpecialParent]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("b7d77403-2622-4b70-a159-2a6a766127c5")] //0374d7b72226704ba1592a6a766127c5
    public sealed class MasterPageHost : Control
    {
        private readonly MasterPagePresenceKey presenceKey;

        /// <summary>
        /// 
        /// </summary>
        public MasterPageHost()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="presenceKey"></param>
        internal MasterPageHost(MasterPagePresenceKey presenceKey)
        {
            this.presenceKey = presenceKey;
            DesignId = presenceKey.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override PresenceKey DeclearingPresenceKey
        {
            get { return presenceKey; }
        }
    }
}