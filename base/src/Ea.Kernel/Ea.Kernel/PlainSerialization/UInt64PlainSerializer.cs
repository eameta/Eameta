using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class UInt64PlainSerializer : AbstractPlainSerializer<UInt64>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, ulong value)
        {
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override UInt64 Deserialize( Kernel kernel, string text )
        {
            return UInt64.Parse( text );
        }
    }
}
