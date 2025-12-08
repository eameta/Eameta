using System;
using System.Data;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SingleType : DataType
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly SingleType Default = new SingleType();

        /// <summary>
        /// 
        /// </summary>
        public SingleType()
            : base(DbType.Single)
        {
        }

        /// <summary>
        /// 数据类型名称
        /// </summary>
        public override string Name
        {
            get { return "Single"; }
        }

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public override object DefaultValue
        {
            get { return 0.0f; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object EmptyValue
        {
            get { return 0.0f; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public override Type NetType
        {
            get { return BaseTypeUtil.TypeSingle; }
        }
    }
}