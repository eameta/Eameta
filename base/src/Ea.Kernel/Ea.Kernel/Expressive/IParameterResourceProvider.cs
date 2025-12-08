using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IParameterResourceProvider : IEnumerable<IParameter>
    {
        /// <summary>
        /// 获取指定名称的参数
        /// </summary>
        /// <param name="name"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        bool TryGet(string name, out IParameter parameter);
    }
}
