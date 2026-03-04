using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class Int32PlainSerializer : AbstractPlainSerializer<int>
    {
        static readonly NumberStyles NumberStyles = NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;


        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override int Deserialize( Kernel kernel, string text )
        {
            return int.Parse(text, NumberStyles, CultureInfo.InvariantCulture);
        }
    }
}
