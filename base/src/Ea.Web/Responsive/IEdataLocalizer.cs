using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 单数据页面定位器
    /// </summary>
    public interface IEdataLocalizer
    {
        /// <summary>
        /// 加入参数到指定参数表中
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="parameters">待加入参数的参数表</param>
        /// <returns></returns>
        void AddParametersTo(IRunningContext runningContext, DataKey dataKey, NameObjectCollection parameters);
    }
}
