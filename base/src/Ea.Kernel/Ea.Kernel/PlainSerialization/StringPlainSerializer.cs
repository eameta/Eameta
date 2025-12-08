using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class StringPlainSerializer : AbstractPlainSerializer<String>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, string value)
        {
            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override String Deserialize( Kernel kernel, string text )
        {
            return text;
        }
    }
}
