using System;
using System.Data;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BooleanType : DataType
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly BooleanType Default = new BooleanType();

        /// <summary>
        /// 
        /// </summary>
        public BooleanType()
            : base(DbType.Boolean)
        {
        }

        /// <summary>
        /// 数据类型名称
        /// </summary>
        public override string Name
        {
            get { return "Boolean"; }
        }

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public override object DefaultValue
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object EmptyValue
        {
            get { return false; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public override Type NetType
        {
            get { return BaseTypeUtil.TypeBoolean; }
        }
    }
}