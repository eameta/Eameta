using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 超大屏幕
    /// </summary>
    [EnumCssTarget(HtmlTag.Div)]
    [EnumCssGroup]
    [GuidAttribute("b4d77403-a69d-4b87-a60a-edea616be209")] //0374d7b49da6874ba60aedea616be209
    public enum JumbotronCssName
    {
        [EnumCssName(EnumCssType.Inbuilt, "jumbotron")]
        Jumbotron,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "jumbotron-fluid")]
        JumbotronFluid
    }
}
