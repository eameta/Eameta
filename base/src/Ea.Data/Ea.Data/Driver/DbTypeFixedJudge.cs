using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Text;
using Ea.Data.Primitive;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class DbTypeFixedJudge: DbTypeJudge
    {
        private readonly DriverDbType driverDbType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driverDbType"></param>
        public DbTypeFixedJudge( DriverDbType driverDbType )
        {
            this.driverDbType = driverDbType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public override DriverDbType GetDriverDbType(AbstractDriver driver, DataType dataType )
        {
            return driverDbType;
        }
    }
}
