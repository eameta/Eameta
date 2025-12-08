using System.Runtime.InteropServices;
using Ea.Globalization;
using Ea.Net;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Generic))]
    [XmlSerializable(IgnoreProperties = new string[] { UsualProperty.VALUE })]
    [GuidAttribute("c6d57403-ceff-45b2-b4d6-b1f9b913f1c0")] //0374d5c6ffceb245b4d6b1f9b913f1c0
    public sealed class BfieldDisplayNameText: AbstractHtmlElementControl, IBfieldControl
    {
        /// <summary>
        /// 
        /// </summary>
        public BfieldDisplayNameText(): base(HtmlTag.Span)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        public BfieldDisplayNameText(string entityName, string bfieldName): this()
        {
            EntityName = entityName;
            BfieldName = bfieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 是否显示冒号
        /// </summary>
        public bool? IsShowColon
        {
            get;
            set;
        }

        /// <summary>
        /// 替代文本
        /// </summary>
        public AbstractText AlternativeText
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetPureText()
        {
            if (AlternativeText != null)
            {
                string text = AlternativeText.Get(RunningContext);
                if (!string.IsNullOrEmpty(text))
                {
                    return text;
                }
            }
            return GetBentity(EntityName).Get(BfieldName).DisplayName.Get(RunningContext) ?? BfieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetText()
        {
            if (IsShowColon.HasValue && IsShowColon.Value)
            {
                return GetPureText() + ":";
            }
            return GetPureText();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            HttpUtil.HtmlEncode(GetText(), writer);
        }
    }
}
