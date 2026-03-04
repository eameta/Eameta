using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 标记所有可设计控件的接口，所有控件都实现了本接口
    /// </summary>
    public interface IDesignIdControl
    {
        /// <summary>
        /// 设计标识（为控件提供唯一标识，在数据资源、表达式资源中需要用到）
        /// </summary>
        Comb DesignId
        {
            get;
        }
    }
}
