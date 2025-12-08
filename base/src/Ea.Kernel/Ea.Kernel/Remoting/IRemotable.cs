using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Remoting
{
    /// <summary>
    /// 
    /// </summary>
    public interface IRemotable
    {
        /// <summary>
        /// 获取远程对象的特征文本
        /// </summary>
        /// <returns></returns>
        string GetFeature();
    }
}
