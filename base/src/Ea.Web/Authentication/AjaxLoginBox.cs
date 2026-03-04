using System;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authentication;
using Ea.Data;
using Ea.Json;
using Ea.Web.Script;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Application)]
    [XmlSerializable]
    [Children]
    [Script(AfterIsModule = true, AfterImports = new string[] { "Ea.Web.Authentication.AjaxLogin.js" })]
    [GuidAttribute("b8d37403-19ef-427b-bddf-9645d7cf6db3")] //0374d3b8ef197b42bddf9645d7cf6db3
    public sealed class AjaxLoginBox : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public AjaxLoginBox(): base(HtmlTag.Form, DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 登录成功跳转页面
        /// </summary>
        public ResponderKey SuccessResponderKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(new AjaxLoginOptions(ClientId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<AjaxLoginOptions>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            AjaxLoginOptions ajaxLoginOptions = DataContext.Get<AjaxLoginOptions>();

            JsonDictionary schema = new JsonDictionary();
            foreach(Type credentialType in Kernel.Extension.SimpleClass(typeof(ICredential)).Types)
            {
                if (credentialType == typeof(IdentityCredential))
                {
                    continue;
                }

                XmlClass xmlClass = XmlClass.GetPool(Kernel).Get(credentialType);
                schema.Add(Plain.Serialize(xmlClass.Id), null);
            }

            JsonDictionary options = new JsonDictionary();
            if (!SuccessResponderKey.IsEmpty)
            {
                options.Add("successResponderUrl", UrlBuilder.Create(RunningContext, SuccessResponderKey).ToAbsoluteUrl(RunningContext, Request));
            }

            ajaxLoginOptions.Javascript.Clear().Append("var ").Append(ClientId).Append("=").Append("new Ea.AjaxLogin(").Append(schema).Comma(options).Append(");");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);
            if (!IsDesigningControl)
            {
                AjaxLoginOptions options = DataContext.Get<AjaxLoginOptions>();
                Script.RegisterAfterJs(options.Javascript.ToString());
            }
        }
    }
}