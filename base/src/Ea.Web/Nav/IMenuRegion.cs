using Ea.Web.Iconic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMenuRegion
    {
        /// <summary>
        /// 开始页
        /// </summary>
        public ResponderKey StartResponderKey
        {
            get;
            set;
        }

        /// <summary>
        /// 开始图标
        /// </summary>
        public IconKey StartIconKey
        {
            get;
            set;
        }
    }
}
