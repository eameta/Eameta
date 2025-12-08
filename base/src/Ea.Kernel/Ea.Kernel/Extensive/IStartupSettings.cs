using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IStartupSettings
    {
        /// <summary>
        /// 是否为空
        /// </summary>
        /// <returns></returns>
        bool IsEmpty();

        /// <summary>
        /// 填充范例
        /// </summary>
        void FillExample();
    }
}
