using System;
using Ea.Data.Driver;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BinaryTypeSqlAdapter : AbstractDataTypeSqlAdapter
    {
        /// <summary>
        /// 
        /// </summary>
        public override Type Type
        {
            get { return typeof (BinaryType); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <returns></returns>
        public override bool IsBlob(DataType dataType, AbstractDriver driver)
        {
            return dataType.Length > 999;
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
            // 二进制常量具有前辍 0x 并且是十六进制数字字符串。这些常量不使用引号。
            byte[] bytes = (byte[]) value;
            return driver.GetBinarySql(bytes);
        }
    }
}