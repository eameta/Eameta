using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 变量源接口
    /// </summary>
    public interface IVariableSource
    {
        /// <summary>
        /// 
        /// </summary>
        Comb Id
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        DataKey DataKey
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        object GetItem(IRunningContext runningContext, VariableName variableName);
    }
}
