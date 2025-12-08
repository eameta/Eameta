using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 分页导航区动态布局
    /// </summary>
    [GuidAttribute("09369d03-12cf-4f1c-8f2f-7c6387e491b9")] //039d3609cf121c4f8f2f7c6387e491b9
    public sealed class PaginationNavDynamicPresence: AbstractDynamicPresence<PaginationNav>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, PaginationNav current)
        {
            current.Controls.Clear();

            // 生成根控件并设置动态布局
            current.AddCss(MdiPartCssName.Pagination).SetDesignTitle("分页导航区");

            HtmlDiv othersArea = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.PaginationOthers)
                .SetDesignTitle("分页导航区其它内容")
                .AppendTo<HtmlDiv>(current.Controls);
            ControlAnatomy.Create<BatchChoiceView>(runningContext).AppendTo(othersArea.Controls);

            // 分页条
            ControlAnatomy.Create<Pagination>(runningContext)
                .SetDynamicPresence(runningContext.Kernel.GetTypeId<PaginationFullDynamicPresence>())
                .AppendTo<Pagination>(current.Controls);
        }
    }
}
