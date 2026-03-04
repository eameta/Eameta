using Ea.Web.UI.Designable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 数据控件筛选器接口
    /// </summary>
    public interface IDataControlFilter
    {
        /// <summary>
        /// 是否匹配
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="creationOptions"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, ControlCreationOptions creationOptions);
    }
}
