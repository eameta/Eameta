using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 批量数据选择结果接口
    /// </summary>
    [TypeAbbreviation(nameof(IEdataChoice))]
    public interface IEdataChoice
    {
        /// <summary>
        /// 实体名
        /// </summary>
        string EntityName { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IList<Comb> GetResult(IRunningContext runningContext);

        /// <summary>
        /// 获取用于获取结果的查询接口
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        ICriteria GetCriteria(IRunningContext runningContext);

    }
}
