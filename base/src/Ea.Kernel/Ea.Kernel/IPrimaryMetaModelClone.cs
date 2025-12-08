using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea
{
    /// <summary>
    /// 主要元模型克隆特殊接口
    /// </summary>
    public interface IPrimaryMetaModelClone
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IPrimaryMetaModel Clone(IRunningContext runningContext);
    }
}
