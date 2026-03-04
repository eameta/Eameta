using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数据全局修正者，修正数据存在的全局性错误，比如：树形数据根节点丢失，或登录账号表缺少默认登录账号
    /// </summary>
    public interface IDataGlobalCorrector
    {
        /// <summary>
        /// 对应的实体表名集合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, string entityName);

        /// <summary>
        /// 执行修正
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        void Correct(IRunningContext runningContext, string entityName);
    }
}
