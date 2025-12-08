using System;
using System.Data;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int32Type : DataType
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly Int32Type Default = new Int32Type();

        /// <summary>
        /// 
        /// </summary>
        public Int32Type() : base(DbType.Int32)
        {
        }

        /// <summary>
        /// 数据类型名称
        /// </summary>
        public override string Name
        {
            get { return "Int32"; }
        }

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public override object DefaultValue
        {
            get { return 0; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object EmptyValue
        {
            get { return 0; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public override Type NetType
        {
            get { return BaseTypeUtil.TypeInt32; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override object RegularImpl(object value)
        {
            if (value.GetType().IsEnum)
            {
                value = (int)value;
            }
            return value;
        }
    }
}