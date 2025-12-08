using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 模版布局提供器接口，用于设计时快速生成布局
    /// TODO: 考虑与IPresenceProvider合并
    /// </summary>
    public interface ITemplatePresenceProvider
    {
        /// <summary>
        /// 主键
        /// </summary>
        Comb Id { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDisplayName(IRunningContext runningContext);

        /// <summary>
        /// 载体类型
        /// </summary>
        ICollection<Type> HostTypes { get; }

        /// <summary>
        /// 载入模版布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parent"></param>
        /// <param name="host"></param>
        void Load(IRunningContext runningContext, Control parent, Control host);
    }
}
