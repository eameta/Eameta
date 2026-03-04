using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDxlSampleService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        T Get<T>(Comb id) where T : DxlSample;

        /// <summary>
        /// 
        /// </summary>
        IEnumerable<DxlSample> All
        {
            get;
        }
    }
}
