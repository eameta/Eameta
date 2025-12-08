using System;
using System.Runtime.Serialization;

namespace Ea.Extensive
{
    /// <summary>
    /// 在载入插件配置信息发生的异常
    /// </summary>
    [Serializable]
    public class AddinLoadException : EaException
    {
        /// <summary>
        /// 
        /// </summary>
        public AddinLoadException()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public AddinLoadException( string message )
            : base( message )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public AddinLoadException( string message, Exception innerException )
            : base( message, innerException )
        {
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected AddinLoadException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}