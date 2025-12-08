using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 与实体相关的数据参数接口
    /// </summary>
    public interface IEdataParameter: IParameter
    {
        /// <summary>
        /// 获取参数可能涉及的所有实体名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        /// <returns></returns>
        IEnumerable<string> GetAllEntityNames(IRunningContext runningContext, EntityConfigurator configurator);

        /// <summary>
        /// 是否匹配
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, EntityConfigurator configurator, string entityName);
    }
}
