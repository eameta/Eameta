using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea
{
    /// <summary>
    /// 获取设计时提示信息接口
    /// </summary>
    public interface IDesigningPrompt
    {
        /// <summary>
        /// 获取设计时提示信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDesigningPrompt(IRunningContext runningContext);
    }
}
