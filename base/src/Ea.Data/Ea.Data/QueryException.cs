using System;
using System.Runtime.Serialization;

namespace Ea.Data
{
    /// <summary>
    /// 执行数据库查询时产生的异常
    /// </summary>
    [Serializable]
    public class QueryException : EaException
    {
        /// <summary>
        /// 执行数据库查询时产生的异常
        /// </summary>
        public QueryException()
        {
        }

        /// <summary>
        /// 执行数据库查询时产生的异常
        /// </summary>
        /// <param name="message"></param>
        public QueryException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// 执行数据库查询时产生的异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public QueryException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 执行数据库查询时产生的异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected QueryException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}