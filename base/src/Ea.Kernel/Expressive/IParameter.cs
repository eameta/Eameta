using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IParameter
    {
        /// <summary>
        /// 参数名（作用域内唯一）
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 参数分类
        /// </summary>
        ParameterType ParameterType { get; }

        /// <summary>
        /// 数据类型
        /// </summary>
        Type Type { get; }

        /// <summary>
        /// 是否是全局参数
        /// </summary>
        bool IsGlobal { get; }

        /// <summary>
        /// 友好参数名（存储时不建议使用）
        /// </summary>
        string FriendlyName { get; }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        DataType GetDataType(IRunningContext runningContext);

        /// <summary>
        /// 获取参数值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        object GetValue(IRunningContext runningContext, ExpressionContext expressionContext);

        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDisplayName(IRunningContext runningContext);
    }
}
