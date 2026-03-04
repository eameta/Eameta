using Ea.Meta;
using Ea.Workflowing.Runtime;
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
    [XmlEnumerable(typeof(OptionalActionSet), false)]
    public sealed class OptionalActionSetCollection : AbstractCombIdentifiedSecondaryMetaModelEnumerable<OptionalActionSet>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="propertyName"></param>
        internal OptionalActionSetCollection(Workflow owner, string propertyName)
        {
            Owner = owner;
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public Workflow Owner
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
        protected override void OnAdded(OptionalActionSet item)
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
            foreach (var optionalActionSet in this)
            {
                optionalActionSet.Initialize(runningContext);
            }
        }
    }
}
