using Ea.Meta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    public interface IGroupByService : IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        GroupBy Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        ICollection<GroupBy> GetAll();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<GroupBy> GetAll(string entityName);
    }
}
