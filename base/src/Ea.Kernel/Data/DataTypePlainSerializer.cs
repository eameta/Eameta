using System;
using System.Collections.Generic;
using System.Text;
using Ea.PlainSerialization;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DataTypePlainSerializer: AbstractPlainSerializer<DataType>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, DataType value)
        {
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override DataType Deserialize( Kernel kernel, string text )
        {
            return DataTypeFactory.Instance.Get( text );
        }
    }
}
