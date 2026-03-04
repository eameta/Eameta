using Ea.Expressive;
using Ea.Meta;
using Ea.Workflowing.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Ea.Workflowing
{
    /// <summary>
    /// 人工活动参与人
    /// </summary>
    public abstract class ManualActivityParticipant: SecondaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ManualActivityParticipantCollection Container
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ManualActivity Parent
        {
            get => Container.Owner;
        }

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 估值计算出实际的参与人
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="activityInstance"></param>
        /// <returns></returns>
        public ICollection<DataKey> Evaluate(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance activityInstance)
        {
            List<DataKey> dataKeys = new List<DataKey>();
            Evaluate(runningContext, dataKeys, activityInstance);
            return dataKeys;
        }

        /// <summary>
        /// 估值计算出实际的参与人
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKeys"></param>
        /// <param name="activityInstance"></param>
        protected virtual void Evaluate(IRunningContext runningContext, List<DataKey> dataKeys, ActivityInstance activityInstance)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            if (Container == null)
            {
                throw new InvalidOperationException($"Cannot invoke initialize method, because {nameof(Container)} is null.");
            }
            InitializeImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InitializeImpl(IRunningContext runningContext)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(Container.PropertyName, Id);
        }
    }
}
