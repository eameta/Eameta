using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDataKeyVariableParameter: IEdataParameter
    {
        /// <summary>
        /// 数据键参数名称
        /// </summary>
        string IdParameterName { get; }

        /// <summary>
        /// 获取表序表达式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        Expression GetEntitySnExpression(IRunningContext runningContext);
    }
}
