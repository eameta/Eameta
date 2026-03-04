using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 页面布局创建控件接口
    /// </summary>
    public interface IResponderPresencePageCreation
    {
        /// <summary>
        /// 注册页面控件
        /// </summary>
        /// <param name="pageControl"></param>
        void RegisterPageControl(AbstractDesignablePageControl pageControl);
    }
}
