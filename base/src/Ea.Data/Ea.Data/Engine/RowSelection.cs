using System;
using System.Diagnostics;
using System.Text;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 行选择
    /// </summary>
    [DebuggerDisplay( "First = {First}, Size = {Size}, TimeOut={Timeout}" )]
    public sealed class RowSelection
    {
        /// <summary>
        /// 未设定值
        /// </summary>
        public static readonly int NoValue = -1;
        
        private int first;
        private int size = NoValue;
        private int timeout = NoValue;

        /// <summary>
        /// 首行位置
        /// </summary>
        public int First
        {
            get { return first; }
            set { first = value; }
        }

        /// <summary>
        /// 最大行数
        /// </summary>
        public int Size
        {
            get { return size; }
            set { size = value; }
        }

        /// <summary>
        /// 超时
        /// </summary>
        public int Timeout
        {
            get { return timeout; }
            set { timeout = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append( "from " ).Append( first )
                .Append( " limit " ).Append( size )
                .Append( " timeout " ).Append( timeout );
            return builder.ToString();
        }
    }
}
