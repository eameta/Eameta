using System;
using System.Data;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ObjectType : DataType
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly ObjectType Default = new ObjectType();

        /// <summary>
        /// 
        /// </summary>
        public ObjectType()
            : base(DbType.Object)
        {
        }

        /// <summary>
        /// 数据类型名称
        /// </summary>
        public override string Name
        {
            get { return "Object"; }
        }

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public override object DefaultValue
        {
            get { return null; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object EmptyValue
        {
            get { return null; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public override Type NetType
        {
            get { return typeof (object); }
        }
    }
}