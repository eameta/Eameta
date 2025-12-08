using System;
using System.Runtime.Serialization;

namespace Ea
{
    /// <summary>
    /// 表示在进行事务处理时发生的异常
    /// </summary>
    [Serializable]
    public class TransactionException : EaException
    {
        /// <summary>
        /// 表示在进行事务处理时发生的异常
        /// </summary>
        public TransactionException()
        {
        }

        /// <summary>
        /// 表示在进行事务处理时发生的异常
        /// </summary>
        /// <param name="message"></param>
        public TransactionException( string message ) : base( message )
        {
        }

        /// <summary>
        /// 表示在进行事务处理时发生的异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public TransactionException( string message, Exception exception ) : base( message, exception )
        {
        }

        /// <summary>
        /// 表示在进行事务处理时发生的异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected TransactionException( SerializationInfo info, StreamingContext context )
            : base( info, context )
        {
        }
    }
}