using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class Int64PlainSerializer : AbstractPlainSerializer<long>
    {
        static readonly NumberStyles NumberStyles = NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, long value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override long Deserialize( Kernel kernel, string text )
        {
            return long.Parse(text, NumberStyles, CultureInfo.InvariantCulture);
        }
    }
}
