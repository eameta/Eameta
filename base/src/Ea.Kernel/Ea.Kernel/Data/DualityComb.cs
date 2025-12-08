using Ea.PlainSerialization;
using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DualityComb: Duality<Comb, Comb>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="one"></param>
        /// <param name="two"></param>
        public DualityComb(Comb one, Comb two): base(one, two)
        {
        }

        #region 简单序列化

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer : AbstractPlainSerializer<DualityComb>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, DualityComb value)
            {
                return String.Concat(Plain.Serialize(value.One), Formatter.DOT, Plain.Serialize(value.Two));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override DualityComb Deserialize(Kernel kernel, string text)
            {
                string[] array = text.Split(Formatter.DOT_CHAR);
                if (array.Length != 2)
                {
                    throw PlainSerializationException.BuildInvalidFormat<DualityComb>(kernel, text);
                }
                return new DualityComb(Plain.DeserializeComb(array[0]), Plain.DeserializeComb(array[1]));
            }
        }

        #endregion
    }
}
