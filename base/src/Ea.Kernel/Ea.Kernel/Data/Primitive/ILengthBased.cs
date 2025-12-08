using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public interface ILengthBased
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        DataType Create( int length );
    }
}
