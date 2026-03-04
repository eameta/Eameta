using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PostgreSqlConnectionString : AbstractPostgreSqlConnectionString
    {
        /// <summary>
        /// 
        /// </summary>
        public override DatabaseType DatabaseType => DatabaseType.PostgreSql;

        /// <summary>
        /// 端口
        /// </summary>
        public override int Port
        {
            get;
            set;
        } = 5432;

        /// <summary>
        /// 
        /// </summary>
        public override int PortDefault => 5432;
    }
}
