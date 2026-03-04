using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ActivityWorkItemCollection: AbstractActivityWorkItemCollection<ActivityWorkItem>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="activityInstance"></param>
        public ActivityWorkItemCollection(ActivityInstance activityInstance) : base(activityInstance, null)
        {
        }
    }
}
