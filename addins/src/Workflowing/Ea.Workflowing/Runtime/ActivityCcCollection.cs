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
    public sealed class ActivityCcCollection: AbstractActivityWorkItemCollection<ActivityCc>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="activityInstance"></param>
        /// <param name="propertyName"></param>
        public ActivityCcCollection(ActivityInstance activityInstance, string propertyName) : base(activityInstance, propertyName)
        {
        }
    }
}
