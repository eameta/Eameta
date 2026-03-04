using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPrecisionBased
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        /// <returns></returns>
        DataType Create( byte precision, byte scale );
    }
}
