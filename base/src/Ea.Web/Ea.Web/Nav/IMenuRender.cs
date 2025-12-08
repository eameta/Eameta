using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMenuRender
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="item"></param>
        /// <param name="writer"></param>
        void BeforeRenderHyperlink(IRunningContext runningContext, MenuItemInstance item, HtmlWriter writer);
    }
}
