using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public enum DatabaseType
    {
        /// <summary>
        /// 未知数据库
        /// </summary>
        Unknown,
        /// <summary>
        /// Ms SQL Server
        /// </summary>
        MsSql,
        /// <summary>
        /// MySQL数据库
        /// </summary>
        MySql,
        /// <summary>
        /// PostgreSQL数据库
        /// </summary>
        PostgreSql,
        /// <summary>
        /// openGauss数据库
        /// </summary>
        OpenGauss,
        /// <summary>
        /// SQLite
        /// </summary>
        Sqlite
    }
}
