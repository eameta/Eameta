using System;
using System.Collections.Generic;
using System.Resources;
using System.Text;

namespace Ea
{
    /// <summary>
    /// <see cref="ResourceManager"/>提供器接口。
    /// </summary>
    public interface IResourceManagerProvider
    {
        /// <summary>
        /// 获取当前程序集的<see cref="ResourceManager"/>。
        /// </summary>
        /// <returns></returns>
        ResourceManager Get();
    }
}
