using System;
using System.Data;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int16Type : DataType
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly Int16Type Default = new Int16Type();

        /// <summary>
        /// 
        /// </summary>
        public Int16Type()
            : base(DbType.Int16)
        {
        }

        /// <summary>
        /// 数据类型名称
        /// </summary>
        public override string Name
        {
            get { return "Int16"; }
        }

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public override object DefaultValue
        {
            get { return (Int16) 0; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object EmptyValue
        {
            get { return (Int16) 0; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public override Type NetType
        {
            get { return BaseTypeUtil.TypeInt16; }
        }
    }
}