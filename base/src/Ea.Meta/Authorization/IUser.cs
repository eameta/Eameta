using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public interface IUser
    {
        /// <summary>
        /// 标识
        /// </summary>
        Comb Id
        {
            get;
        }

        /// <summary>
        /// 所属人员标识
        /// </summary>
        DataKey PersonKey
        {
            get;
        }

        /// <summary>
        /// 显示名
        /// </summary>
        string DisplayName
        {
            get;
        }
    }
}
