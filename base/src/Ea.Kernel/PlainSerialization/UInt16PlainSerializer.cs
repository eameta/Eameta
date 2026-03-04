using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class UInt16PlainSerializer : AbstractPlainSerializer<UInt16>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, ushort value)
        {
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override UInt16 Deserialize( Kernel kernel, string text )
        {
            return UInt16.Parse( text );
        }
    }
}
