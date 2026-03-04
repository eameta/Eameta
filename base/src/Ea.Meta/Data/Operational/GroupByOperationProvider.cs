using Ea.Data.Grouping;
using Ea.Operational;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    sealed class GroupByOperationProvider : IOperationProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICollection<Operation> GetAll(IRunningContext runningContext)
        {
            ICollection<GroupBy> groupbys = runningContext.Service<IGroupByService>().GetAll();
            List<Operation> results = new List<Operation>(groupbys.Count);
            foreach(GroupBy groupBy in groupbys)
            {
                results.Add(new GroupByOperation(runningContext, groupBy));
            }
            return results;
        }
    }
}
