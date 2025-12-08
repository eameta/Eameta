using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Web.UI;
using Ea.Web.UI.Designable;

namespace Ea.Web.Operational
{
    /// <summary>
    /// 操作控件应实现的接口
    /// </summary>
    public interface IOperationControl: IRequiredControlInterface
    {
        /// <summary>
        /// 操作控件
        /// </summary>
        Comb OperationId
        {
            get;
            set;
        }
    }
}
