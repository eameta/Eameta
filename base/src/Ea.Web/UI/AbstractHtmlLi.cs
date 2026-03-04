namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [HtmlTag(HtmlTag.Li)]
    [SpecialParent(typeof(AbstractHtmlLiContainer), true)]
    public abstract class AbstractHtmlLi: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public AbstractHtmlLi()
            : base(HtmlTag.Li)
        {
        }
    }
}
