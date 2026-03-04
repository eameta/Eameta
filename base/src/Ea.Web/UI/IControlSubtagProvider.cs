using System.Collections.Generic;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件子标签提供器接口
    /// </summary>
    public interface IControlSubtagProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        ICollection<ControlSubtag> Get(Kernel kernel);
    }
}
