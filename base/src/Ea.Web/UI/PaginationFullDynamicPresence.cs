using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 分页条动态布局（完整）
    /// </summary>
    [GuidAttribute("bbd77403-2d35-4aae-b37e-1e803a770a11")] //0374d7bb352dae4ab37e1e803a770a11
    public sealed class PaginationFullDynamicPresence: AbstractDynamicPresence<Pagination>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, Pagination current)
        {
            Pagination.LoadTableBottom(current, 3);
        }
    }
}
