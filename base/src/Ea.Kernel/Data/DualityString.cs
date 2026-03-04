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
    public sealed class DualityString : Duality<string, string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="one"></param>
        /// <param name="two"></param>
        public DualityString(string one, string two): base(one, two)
        {
        }

        #region 简单序列化

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer : AbstractPlainSerializer<DualityString>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, DualityString value)
            {
                return Plain.Serialize(new string[] { value.One, value.Two });
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override DualityString Deserialize(Kernel kernel, string text)
            {
                string[] array = Plain.DeserializeStringArray(text);
                if (array.Length != 2)
                {
                    throw PlainSerializationException.BuildInvalidFormat<DualityString>(kernel, text);
                }
                return new DualityString(array[0], array[1]);
            }
        }

        #endregion
    }
}
