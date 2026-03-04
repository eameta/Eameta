using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Ea.Xml;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("91d77403-5a18-4716-a7e1-68beb07f2e65")] //0374d791185a1647a7e168beb07f2e65
    public sealed class EnumText: AbstractText
    {
        private TypedEnum value;

        /// <summary>
        /// 
        /// </summary>
        public EnumText()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public EnumText(object value)
        {
            Value = new TypedEnum(value);
        }

        /// <summary>
        /// 
        /// </summary>
        public TypedEnum Value
        {
            get { return value; }
            set { this.value = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
        {
            return Value == null || Value.Value == null ? null : runningContext.Kernel.Resource.GetString(Value.Value, culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesignPrompt(IRunningContext runningContext)
        {
            return InnerGet(runningContext, Thread.CurrentThread.CurrentUICulture);
        }
    }
}
