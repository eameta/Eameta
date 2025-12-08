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
    internal sealed class DbTypePrecisionBasedJudge : DbTypeJudge
    {
        private readonly DbType dbType;
        private readonly SortedList<int, DriverDbType> list = new SortedList<int, DriverDbType>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbType"></param>
        public DbTypePrecisionBasedJudge( DbType dbType )
        {
            this.dbType = dbType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driverDbType"></param>
        /// <param name="maxSize"></param>
        public void Register( DriverDbType driverDbType, int maxSize )
        {
            list.Add( maxSize, driverDbType );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public override DriverDbType GetDriverDbType(AbstractDriver driver, DataType dataType)
        {
            Debug.Assert(dataType != null);
            Debug.Assert(dataType.PrecisionBased);

            DriverDbType result;
            if (list.TryGetValue(dataType.Precision, out result))
            {
                return result.Create(driver, dataType);
            }

            foreach (int key in list.Keys)
            {
                if (key >= dataType.Precision)
                {
                    return list[key].Create(driver, dataType);
                }
            }

            throw new QueryException(String.Format("找不到{0}匹配的数据库数据类型。", dataType));
        }
    }
}
