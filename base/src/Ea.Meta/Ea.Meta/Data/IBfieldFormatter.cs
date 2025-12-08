using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 字段数据格式化器接口
    /// </summary>
    public interface IBfieldFormatter
    {
        /// <summary>
        /// 媒介类型，实现媒介接口<see cref="IMedia"/>
        /// </summary>
        Type MediaType { get; }

        /// <summary>
        /// 字段类型，继承自字段接口<see cref="Bfield"/>
        /// </summary>
        Type BfieldType { get; }

        /// <summary>
        /// 格式化指定字段数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="media"></param>
        /// <param name="bfield"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        string Format(IRunningContext runningContext, IMedia media, Bfield bfield, Edata data);
    }
}
