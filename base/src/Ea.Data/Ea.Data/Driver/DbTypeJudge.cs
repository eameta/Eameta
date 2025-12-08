using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Text;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 
    /// </summary>
    internal abstract class DbTypeJudge
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public abstract DriverDbType GetDriverDbType(AbstractDriver driver, DataType dataType );
    }
}
