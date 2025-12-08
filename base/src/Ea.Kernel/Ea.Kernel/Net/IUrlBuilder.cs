using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Net
{
    /// <summary>
    /// Url生成器接口
    /// </summary>
    public interface IUrlBuilder
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string ToUrl(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pathBase"></param>
        /// <returns></returns>
        string ToAbsoluteUrl(IRunningContext runningContext, string pathBase);

        /// <summary>
        /// 加入参数
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        void Add(string name, object value);
    }
}
