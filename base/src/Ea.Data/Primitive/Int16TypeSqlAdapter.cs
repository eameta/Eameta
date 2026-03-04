using System;
using Ea.Data.Driver;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class Int16TypeSqlAdapter : AbstractDataTypeSqlAdapter
    {
        /// <summary>
        /// 
        /// </summary>
        public override Type Type
        {
            get { return typeof (Int16Type); }
        }

        /// <summary>
        /// 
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