using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式资源及上下文提供器的提供器接口（用于生成默认包含的表达式资源及上下文提供器）
    /// </summary>
    public interface IExpressionResourceAndContextProviderProvider
    {
        /// <summary>
        /// 是否动态（即数据相关）
        /// </summary>
        bool IsDynamic { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IExpressionResourceProvider CreateResource(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IExpressionContextProvider CreateContext(IRunningContext runningContext);
    }
}
