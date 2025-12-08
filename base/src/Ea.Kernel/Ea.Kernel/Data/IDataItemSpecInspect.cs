using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数据项规格探查接口
    /// </summary>
    public interface IDataItemSpecInspect
    {
        /// <summary>
        /// 探查
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataItemResource"></param>
        /// <returns></returns>
        string Inspect(IRunningContext runningContext, DataItemResource dataItemResource);
    }
}
