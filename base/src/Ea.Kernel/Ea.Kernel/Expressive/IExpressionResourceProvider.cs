using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式资源提供器，用于对当前的表达式资源进行补充
    /// </summary>
    public interface IExpressionResourceProvider
    {
        /// <summary>
        /// 变量源资源提供器
        /// </summary>
        IVariableSourceResourceProvider VariableSources { get; }

        /// <summary>
        /// 参数资源提供器
        /// </summary>
        IParameterResourceProvider Parameters { get; }

        /// <summary>
        /// 是否已初始化
        /// </summary>
        bool Initialized { get; }

        /// <summary>
        /// 执行初始化
        /// </summary>
        /// <param name="runningContext"></param>
        IExpressionResourceProvider Initialize(IRunningContext runningContext);
    }
}
