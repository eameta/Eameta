using System;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("acd77403-e5c9-4563-9b95-af3486f96a41")] //0374d7acc9e563459b95af3486f96a41
    public sealed class HtmlCssStyleProperty
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlCssStyleProperty()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public HtmlCssStyleProperty(string name, string value)
        {
            Name = name;
            Value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public HtmlCssStyleProperty(HtmlStyle name, string value)
        {
            EnumName = name;
            Name = HtmlWriter.GetStyleName(name);
            Value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public HtmlStyle EnumName
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get;
            set;
        }

        /// <summary>
        /// 所属组标识
        /// </summary>
        public Comb GroupId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="builder"></param>
        internal void InternalWrite(IRunningContext runningContext, HttpRequest httpRequest, StringBuilder builder)
        {
            builder.Append(Name ?? HtmlWriter.GetStyleName(EnumName)).Append(':').Append(CssParser.InternalProcessUrl(runningContext, httpRequest, Value));
        }
    }
}