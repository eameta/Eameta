using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// JoinBentity的Parent属性值对象应实现的接口
    /// </summary>
    public interface IJoinBentityParent
    {
        /// <summary>
        /// 
        /// </summary>
        Bentity Bentity { get; }
    }
}
