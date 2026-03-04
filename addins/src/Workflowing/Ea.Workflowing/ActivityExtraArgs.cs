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
    public class ActivityExtraArgs
    {
        /// <summary>
        /// 
        /// </summary>
        public Comb ActivityId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public HashSet<DataKey> Participants
        {
            get;
        } = new HashSet<DataKey>();
    }
}
