using System;
using System.Data;
using Ea.Data.Driver;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class Int32TypeSqlAdapter : AbstractDataTypeSqlAdapter
    {
        /// <summary>
        /// 
        /// </summary>
        public override Type Type
        {
            get { return typeof(Int32Type); }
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
            return value.ToString();
        }
    }
}