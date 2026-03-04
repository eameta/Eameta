using System;
using System.Data;
using Ea.Data.Driver;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class DateTimeTypeSqlAdapter : AbstractDataTypeSqlAdapter
    {
        /// <summary>
        /// 
        /// </summary>
        public override Type Type
        {
            get { return typeof (DateTimeType); }
        }

        /// <summary>
        /// 转换对象为数据库字符串
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public override string ObjectToSql(DataType dataType, AbstractDriver driver, object value)
        {
            return String.Concat("'", ((DateTime) value).ToString("yyyy-MM-dd HH:mm:ss"), "'");
        }
    }
}