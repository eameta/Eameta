using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public interface IKernelGetter
    {
        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        object Get(Kernel kernel);
    }
}
