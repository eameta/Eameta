using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Nav
{
    /// <summary>
    /// MDI页面打开方式
    /// </summary>
    public enum MdiOpenMethod
    {
        /// <summary>
        /// 新建
        /// </summary>
        New,
        /// <summary>
        /// 激活或新建（先尝试激活目标窗口，如果没有或已经是当前窗口，则新建）
        /// </summary>
        ActiveNew,
        /// <summary>
        /// 激活（尝试激活目标窗口，没有则忽略）
        /// </summary>
        Active,
        /// <summary>
        /// 单例
        /// </summary>
        Singleton
    }
}
