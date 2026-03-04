using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class EdataChoiceCriteria : IEdataChoice
    {
        readonly ICriteria criteria;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        public EdataChoiceCriteria(ICriteria criteria)
        {
            EntityName = criteria.EntityName;
            criteria.Disable();
            this.criteria = criteria;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IList<Comb> GetResult(IRunningContext runningContext)
        {
            return GetCriteria(runningContext).GetIds();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICriteria GetCriteria(IRunningContext runningContext)
        {
            return criteria.Enable(runningContext.Actuator<IDao>()).SetFirstResult(0);
        }
    }
}
