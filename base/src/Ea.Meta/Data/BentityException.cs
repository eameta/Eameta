using System;
using System.Runtime.Serialization;

namespace Ea.Data
{
    /// <summary>
    /// 表单异常
    /// </summary>
    [Serializable]
    public class BentityException : EaException
    {
        /// <summary>
        /// 实体表异常
        /// </summary>
        public BentityException()
        {
        }

        /// <summary>
        /// 实体表异常
        /// </summary>
        /// <param name="message"></param>
        public BentityException( string message )
            : base( message )
        {
        }

        /// <summary>
        /// 实体表异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public BentityException( string message, Exception innerException )
            : base( message, innerException )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected BentityException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}