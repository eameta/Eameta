using System;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Json;
using Ea.Net;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 超链接控件
    /// </summary>
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.A)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Usual))]
    [GuidAttribute("abd77403-cd4b-49b3-be8f-c35cf0c0d125")] //0374d7ab4bcdb349be8fc35cf0c0d125
    public sealed class HtmlA : AbstractHtmlA
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlA()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public override string Href { get => base.Href; set => base.Href = value; }

        #region 静态方法 - 创建控件

        /// <summary>
        /// 创建目标页面的链接
        /// </summary>
        /// <typeparam name="T">目标页面类型</typeparam>
        /// <param name="runningContext"></param>
        /// <param name="text">内容文本，为null时采用类型资源名</param>
        /// <returns></returns>
        public static HtmlA Create<T>(IRunningContext runningContext, string text = null)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            HtmlA hyperlink = new HtmlA();
            if (text == null)
            {
                text = runningContext.Kernel.Resource.GetString(typeof(T)) ?? typeof(T).Name;
            }
            hyperlink.Content = text;
            hyperlink.ResponderKey = Responder.Get<T>(runningContext).Key;
            return hyperlink;
        }

        #endregion
    }
}
