using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CharPlainSerializer: AbstractPlainSerializer<char>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, char value)
        {
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override char Deserialize( Kernel kernel, string text )
        {
            if ( text.Length == 1 )
            {
                return text[0];
            }
            else
            {
                throw new EaException( String.Format( "无法将“{0}”转换为字符值。", text ) );
            }
        }
    }
}
