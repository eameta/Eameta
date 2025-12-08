using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 表字段控件
    /// </summary>
    public interface IBfieldControl: IEntityControl
    {
        /// <summary>
        /// 表字段名
        /// </summary>
        string BfieldName
        {
            get;
            set;
        }
    }
}
