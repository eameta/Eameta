using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class PlainSerializationException: EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public PlainSerializationException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public PlainSerializationException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected PlainSerializationException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public static PlainSerializationException BuildInvalidFormat<T>(Kernel kernel, string text)
        {
            return new PlainSerializationException(Formatter.String(Resources.Ex_Ea_PlainSerialization_InvalidFormat, text, kernel.Resource.GetString(typeof(T)) ?? typeof(T).Name));
        }
    }
}
