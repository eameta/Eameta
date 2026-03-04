using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 由多个部件组成的控件应实现接口
    /// </summary>
    public interface IMultipartsControl
    {
        /// <summary>
        /// 获取部件的客户端标识数组
        /// </summary>
        /// <returns></returns>
        string[] GetPartClientIds();
    }
}
