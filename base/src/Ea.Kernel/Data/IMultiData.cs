using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMultiData
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        object Get(int index);

        /// <summary>
        /// 
        /// </summary>
        int Count{ get;}
    }
}
