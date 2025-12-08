using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public static class SqlPersistence
    {
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_SQL = "Sql";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_COMMENT = "Comment";
        /// <summary>
        /// 消耗时长
        /// </summary>
        public const string FIELD_TIME_SPAN = "TimeSpan";

        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_COMMENT_LENGTH = 200;
    }
}
