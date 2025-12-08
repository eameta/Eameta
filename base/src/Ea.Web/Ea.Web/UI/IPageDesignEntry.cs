using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 页面设计入口控件接口
    /// </summary>
    public interface IPageDesignEntry
    {
        /// <summary>
        /// 注册页面控件（用以分析出所有与本页面相关的元模型）
        /// </summary>
        /// <param name="pageControl"></param>
        void RegisterPageControl(AbstractPageControl pageControl);
    }
}
