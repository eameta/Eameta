using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LogItem
    {
        internal const string LEVEL_DEBUG = "DEBUG";
        internal const string LEVEL_INFO = "INFO";
        internal const string LEVEL_WARN = "WARN";
        internal const string LEVEL_ERROR = "ERROR";
        internal const string LEVEL_FATAL = "FATAL";

        private readonly LogLevel level;
        private readonly string message;
        private readonly string content;
        private readonly Exception exception;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="level"></param>
        /// <param name="message"></param>
        /// <param name="content"></param>
        /// <param name="exception"></param>
        public LogItem(LogLevel level, string message, string content, Exception exception)
        {
            this.level = level;
            this.message = message;
            this.content = content;
            this.exception = exception;
        }

        /// <summary>
        /// 
        /// </summary>
        public LogLevel Level
        {
            get { return level; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Message
        {
            get { return message; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Content
        {
            get { return content; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Exception Exception
        {
            get { return exception; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <returns></returns>
        public static LogItem Error(string message, Exception exception)
        {
            return new LogItem(LogLevel.ERROR, message, null, exception);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <returns></returns>
        public static LogItem Fatal(string message, Exception exception)
        {
            return new LogItem(LogLevel.FATAL, message, null, exception);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static LogLevel GetLevel(int value)
        {
            switch(value)
            {
                case 1:
                    return LogLevel.DEBUG;

                case 2:
                    return LogLevel.INFO;

                case 3:
                    return LogLevel.WARN;

                case 4:
                    return LogLevel.ERROR;

                case 5:
                    return LogLevel.FATAL;

                case 0:
                    return LogLevel.ALL;

                default:
                    return LogLevel.OFF;
            }
        }
    }
}
