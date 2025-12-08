namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public static class ControlExtensions
    {
        /// <summary>
        /// 用ColAuto包装
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public static HtmlDiv WrapColAuto(this Control control)
        {
            HtmlDiv colAuto = new HtmlDiv();
            colAuto.AddCss(LayoutCssName.ColAuto);
            colAuto.Controls.Add(control);
            return colAuto;
        }

        /// <summary>
        /// 用ColAuto包装，并设置垂直居中
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public static HtmlDiv WrapColAutoVtCenter(this Control control)
        {
            HtmlDiv colAuto = new HtmlDiv();
            colAuto.AddCss(LayoutCssName.ColAuto, DisplayCssName.DFlex, FlexCssName.AlignItemsCenter);
            colAuto.Controls.Add(control);
            return colAuto;
        }
    }
}
