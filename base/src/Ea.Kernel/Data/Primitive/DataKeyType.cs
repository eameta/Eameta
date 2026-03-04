using System;
using System.Data;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataKeyType : DataType
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly DataKeyType Default = new DataKeyType();

        /// <summary>
        /// 
        /// </summary>
        public DataKeyType() : base(DbType.Object)
        {
        }

        /// <summary>
        /// 数据类型名称
        /// </summary>
        public override string Name
        {
            get { return "DataKey"; }
        }

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public override object DefaultValue
        {
            get { return DataKey.Empty; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object EmptyValue
        {
            get { return DataKey.Empty; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public override Type NetType
        {
            get { return typeof(DataKey); }
        }
    }
}