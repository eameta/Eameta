using Ea.Data.Driver;
using System;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// 数据库对象名
    /// </summary>
    public sealed class DbObjectName
    {
        /// <summary>
        /// 数据库对象名
        /// </summary>
        /// <param name="value"></param>
        public DbObjectName(string value)
        {
            Value = value;
        }

        /// <summary>
        /// 数据库对象名
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="value"></param>
        public DbObjectName(AbstractDriver driver, string value)
        {
            Value = value;
            QuotedValue = driver.QuoteName(Value);
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string QuotedValue
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <returns></returns>
        public override string ToString()
        {
            return QuotedValue ?? Value;
        }
    }
}