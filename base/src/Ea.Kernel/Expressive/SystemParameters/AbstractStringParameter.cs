using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Primitive;

namespace Ea.Expressive.SystemParameters
{
    /// <summary>
    /// 整数参数基类
    /// </summary>
    public abstract class AbstractStringParameter : AbstractSystemParameter
    {
        /// <summary>
        /// 数据类型
        /// </summary>
        public override sealed Type Type
        {
            get { return BaseTypeUtil.TypeString; }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual int Length
        {
            get;
        }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override sealed DataType GetDataType(IRunningContext runningContext)
        {
            return new StringType(Length);
        }
    }
}
