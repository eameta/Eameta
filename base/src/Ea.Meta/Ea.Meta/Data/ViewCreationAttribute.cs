using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class ViewCreationAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        public ViewCreationAttribute(Type dataType)
        {
            DataType = dataType;
        }

        /// <summary>
        /// 精度位数
        /// </summary>
        public Type DataType
        {
            get;
        }

        /// <summary>
        /// 长度
        /// </summary>
        public int Length
        {
            get;
            set;
        }

        /// <summary>
        /// 精度
        /// </summary>
        public int Precision
        {
            get;
            set;
        }

        /// <summary>
        /// 小数位
        /// </summary>
        public int Scale
        {
            get;
            set;
        }
    }
}
