using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 绑定数据的控件应实现的接口。
    /// </summary>
    public interface IDataControl
    {
        /// <summary>
        /// 数据名
        /// </summary>
        string DataName
        {
            get;
            set;
        }
    }
}
