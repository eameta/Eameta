using System;
using System.Runtime.Serialization;

namespace Ea.Data
{
    /// <summary>
    /// 实体表异常
    /// </summary>
    [Serializable]
    public class EntityException : EaException
    {
        /// <summary>
        /// 实体表异常
        /// </summary>
        public EntityException()
        {
        }

        /// <summary>
        /// 实体表异常
        /// </summary>
        /// <param name="message"></param>
        public EntityException( string message )
            : base( message )
        {
        }

        /// <summary>
        /// 实体表异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public EntityException(string message, Exception innerException)
            : base( message, innerException )
        {
        }
        
        /// <summary>
        /// 实体表异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected EntityException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}