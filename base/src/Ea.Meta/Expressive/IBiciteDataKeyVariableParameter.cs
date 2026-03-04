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
    public interface IBiciteDataKeyVariableParameter: IDataKeyVariableParameter
    {
        /// <summary>
        /// 实体序号参数名称
        /// </summary>
        string EntitySnParameterName { get; }
    }
}
