using Ea.Data;
using Ea.Web.Iconic;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractHtmlButton : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected AbstractHtmlButton()
            : base(HtmlTag.Button)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected AbstractHtmlButton(DataResourceCreatingType dataResourceCreatingType)
            : base(HtmlTag.Button, dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool FocusInEnable
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool EnableFocusOut
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            CssName.Add(BtnCssName.Btn, BtnCssName.BtnPrimary);
        }
    }
}