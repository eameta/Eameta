using System;
using System.Data;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int64Type : DataType
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly Int64Type Default = new Int64Type();

        /// <summary>
        /// 
        /// </summary>
        public Int64Type() : base(DbType.Int64)
        {
        }

        /// <summary>
        /// 数据类型名称
        /// </summary>
        public override string Name
        {
            get { return "Int64"; }
        }

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public override object DefaultValue
        {
            get { return 0L; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object EmptyValue
        {
            get { return 0L; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public override Type NetType
        {
            get { return BaseTypeUtil.TypeInt64; }
        }
    }
}