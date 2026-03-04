using System;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BooleanPlainSerializer : AbstractPlainSerializer<bool>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, bool value)
        {
            return Plain.Serialize(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override bool Deserialize(Kernel kernel, string text)
        {
            return Plain.InternalDeserializeBoolean(text);
        }
    }
}