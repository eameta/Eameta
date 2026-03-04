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
    internal sealed class DbTypeLengthBasedJudge: DbTypeJudge
    {
        private readonly DbType dbType;
        private readonly SortedList<int, DriverDbType> list = new SortedList<int, DriverDbType>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbType"></param>
        public DbTypeLengthBasedJudge( DbType dbType )
        {
            this.dbType = dbType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driverDbType"></param>
        /// <param name="maxLength"></param>
        public void Register( DriverDbType driverDbType, int maxLength )
        {
            if ( !list.ContainsKey( maxLength ) )
            {
                list.Add( maxLength, driverDbType );
            }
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
            Debug.Assert(dataType.LengthBased);

            int length;
            if (dataType is StringType)
            {
                length = driver.GetCharacterDbTypeLength(dataType);
            }
            else
            {
                length = dataType.Length;
            }

            DriverDbType result;
            if (list.TryGetValue(length, out result))
            {
                return result;
            }

            foreach (int key in list.Keys)
            {
                if (key >= length)
                {
                    return list[key].Create(driver, dataType);
                }
            }

            throw new QueryException(String.Format("找不到{0}匹配的数据库数据类型。", dataType));
        }
    }
}
