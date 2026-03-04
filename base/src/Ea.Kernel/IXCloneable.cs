using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 高级克隆接口
    /// </summary>
    public interface IXCloneable
    {
        /// <summary>
        /// 高级克隆
        /// </summary>
        /// <param name="cloneContext">克隆上下文</param>
        /// <param name="deepClone">深度克隆</param>
        /// <returns></returns>
        object Clone( CloneContext cloneContext, bool deepClone );
    }
}
