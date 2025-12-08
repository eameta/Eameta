using System;
using System.Data;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DoubleType : DataType
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly DoubleType Default = new DoubleType();

        /// <summary>
        /// 
        /// </summary>
        public DoubleType()
            : base(DbType.Double)
        {
        }

        /// <summary>
        /// 数据类型名称
        /// </summary>
        public override string Name
        {
            get { return "Double"; }
        }

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public override object DefaultValue
        {
            get { return 0.0D; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object EmptyValue
        {
            get { return 0.0D; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public override Type NetType
        {
            get { return typeof (double); }
        }
    }
}