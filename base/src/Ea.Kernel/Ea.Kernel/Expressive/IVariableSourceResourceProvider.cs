using System.Collections.Generic;
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IVariableSourceResourceProvider: IEnumerable<DataItemResource>
    {
        /// <summary>
        /// 获取指定数据源前缀的数据项资源
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="dataItemResource"></param>
        /// <returns></returns>
        bool TryGet(string sourcePrefix, out DataItemResource dataItemResource);
    }
}
