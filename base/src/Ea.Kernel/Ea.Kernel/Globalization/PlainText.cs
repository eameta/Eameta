using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("91d77403-b844-4898-bbee-b8753faefca8")] //0374d79144b89848bbeeb8753faefca8
    public sealed class PlainText: AbstractText
    {
        private string value;

        /// <summary>
        /// 
        /// </summary>
        public PlainText()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public PlainText(string value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlElementAttribute(false)]
        public string Value
        {
            get { return value; }
            set { this.value = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static implicit operator PlainText(string text)
        {
            return new PlainText(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
        {
            return Value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesignPrompt(IRunningContext runningContext)
        {
            return Value;
        }
    }
}
