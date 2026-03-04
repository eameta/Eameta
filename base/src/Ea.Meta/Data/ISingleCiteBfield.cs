using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 单表引用字段
    /// </summary>
    public interface ISingleCiteBfield
    {
        /// <summary>
        /// 
        /// </summary>
        Bentity TargetBentity
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEntitySingleCite SingleCite
        {
            get;
        }
    }
}
