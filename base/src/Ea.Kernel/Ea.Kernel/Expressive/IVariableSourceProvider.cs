using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IVariableSourceProvider
    {
        /// <summary>
        /// 获取指定名称的变量源数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="variableSource"></param>
        /// <returns></returns>
        bool TryGet(IRunningContext runningContext, string sourcePrefix, out IVariableSource variableSource);
    }
}
