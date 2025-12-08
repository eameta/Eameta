using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式上下文提供器接口
    /// </summary>
    public interface IExpressionContextProvider
    {
        /// <summary>
        /// 变量来源提供器
        /// </summary>
        IVariableSourceProvider VariableSources { get; }

        /// <summary>
        /// 参数提供器
        /// </summary>
        IParameterProvider Parameters { get; }
    }
}
