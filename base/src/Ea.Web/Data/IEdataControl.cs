using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Data
{
    /// <summary>
    /// 绑定 <see cref="Edata"/> 型数据的控件应实现的接口。
    /// </summary>
    public interface IEdataControl : IEntityControl, IDataControl
    {
        /// <summary>
        /// 关系前缀
        /// </summary>
        string JoinPrefix
        {
            get;
            set;
        }
    }
}
