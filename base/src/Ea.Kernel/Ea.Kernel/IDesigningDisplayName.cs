using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea
{
    /// <summary>
    /// 设计时显示名接口
    /// </summary>
    public interface IDesigningDisplayName
    {
        /// <summary>
        /// 获取设计时的显示名称
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDesigningDisplayName(IRunningContext runningContext);
    }
}
