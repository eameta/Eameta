using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Engine
{
    /// <summary>
    /// Join子句查询接口
    /// </summary>
    public interface IJoinCriteria: ICriteria
    {
        /// <summary>
        /// 内嵌查询接口
        /// </summary>
        ICriteria InbuiltCriteria
        {
            get;
        }
    }
}
