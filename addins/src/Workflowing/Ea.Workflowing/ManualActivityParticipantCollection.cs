using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(ManualActivityParticipant), true)]
    public sealed class ManualActivityParticipantCollection: AbstractCombIdentifiedReorderableSecondaryMetaModelEnumerable<ManualActivityParticipant>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="propertyName"></param>
        internal ManualActivityParticipantCollection(ManualActivity owner, string propertyName)
        {
            Owner = owner;
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public ManualActivity Owner
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected override void OnAdded(ManualActivityParticipant item)
        {
            base.OnAdded(item);
            item.Container = this;
            item.SetParentMetaModel(Owner);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            foreach(ManualActivityParticipant item in this)
            {
                item.Initialize(runningContext);
            }
        }
    }
}
