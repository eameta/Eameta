using System;
using System.Data;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ByteType : DataType
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly ByteType Default = new ByteType();

        /// <summary>
        /// 
        /// </summary>
        public ByteType()
            : base(DbType.Byte)
        {
        }

        /// <summary>
        /// 数据类型名称
        /// </summary>
        public override string Name
        {
            get { return "Byte"; }
        }

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public override object DefaultValue
        {
            get { return Byte.MinValue; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object EmptyValue
        {
            get { return Byte.MinValue; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public override Type NetType
        {
            get { return BaseTypeUtil.TypeByte; }
        }
    }
}