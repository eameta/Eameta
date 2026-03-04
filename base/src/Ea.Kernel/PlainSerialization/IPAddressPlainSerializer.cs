using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class IPAddressPlainSerializer : AbstractPlainSerializer<IPAddress>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, IPAddress value)
        {
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override IPAddress Deserialize(Kernel kernel, string text)
        {
            return IPAddress.Parse(text);
        }
    }
}
