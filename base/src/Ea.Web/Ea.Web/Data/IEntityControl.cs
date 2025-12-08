using Ea.Web.UI.Designable;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Data
{
    /// <summary>
    /// 实体表控件应实现的接口
    /// </summary>
    public interface IEntityControl: IRequiredControlInterface
    {
        /// <summary>
        /// 实体表名
        /// </summary>
        string EntityName
        {
            get;
            set;
        }
    }
}
