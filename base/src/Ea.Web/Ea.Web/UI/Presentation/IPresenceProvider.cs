using System;
using System.Collections.Generic;
using System.Text;
using Ea.Design;
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 布局提供器接口
    /// </summary>
    public interface IPresenceProvider
    {
        /// <summary>
        /// 计算与指定根控件的匹配，并返回匹配结果
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root">根控件</param>
        /// <returns></returns>
        MatchLevel Match(IRunningContext runningContext, Control root);

        /// <summary>
        /// 创建布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root">根控件</param>
        void Create(IRunningContext runningContext, Control root);
    }
}
