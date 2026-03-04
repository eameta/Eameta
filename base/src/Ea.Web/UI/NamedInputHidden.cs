using Ea.Globalization;
using Ea.Xml;
using System;

namespace Ea.Web.UI
{
    /// <summary>
    /// 命名隐藏输入框，用于存储外部请求提交的值，以便在回发后继续使用
    /// </summary>
    public sealed class NamedInputHidden : AbstractHtmlElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public NamedInputHidden() : base(HtmlTag.Input)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public NamedInputHidden(string name) : base(HtmlTag.Input)
        {
            Name = name;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 初始值
        /// </summary>
        public string InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetCurrentValue()
        {
            if (IsPostBack)
            {
                string value;
                if (Form.TryGetString(Name ?? UniqueId, out value))
                {
                    return value;
                }
                else
                {
                    return InitialValue;
                }
            }
            else
            {
                return InitialValue;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes attributes)
        {
            base.PrepareAttributeJustRender(attributes);
            attributes.Add(HtmlAttribute.Type, HtmlAttributeValue.HIDDEN);
            attributes.Add(HtmlAttribute.Name, Name ?? UniqueId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            string valueString;
            if (IsPostBack)
            {
                if (!Form.TryGetString(Name ?? UniqueId, out valueString))
                {
                    valueString = InitialValue;
                }
            }
            else
            {
                valueString = InitialValue;
            }

            if (!string.IsNullOrEmpty(valueString))
            {
                Attributes.Add(HtmlAttribute.Value, valueString);
            }

            base.Render(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out string value)
        {
            return Form.TryGetString(Name ?? UniqueId, out value);
        }
    }
}