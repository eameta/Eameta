using Ea.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 动态布局接口
    /// </summary>
    public interface IDynamicPresence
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
        Type HostType { get; }

        /// <summary>
        /// 载入动态布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="host"></param>
        void Load(IRunningContext runningContext, bool designing, Control parent, Control host);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="host"></param>
        /// <returns></returns>
        ICollection<ValueDisplay<Comb>> GetAllAppearances(IRunningContext runningContext, Control host);
    }
}
