using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("e4d57403-f914-4fd6-afd4-05000972c946")] //0374d5e414f9d64fafd405000972c946
    public sealed class CssNameCssNameItem : CssNameItem
    {
        private CssName value;

        /// <summary>
        /// 
        /// </summary>
        public CssNameCssNameItem()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal CssNameCssNameItem(CssName value)
        {
#if DEBUG
            Debug.AssertIsNotNull(value);
#endif
            this.Value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public CssName Value
        {
            get { return value; }
            set
            {
                if (object.ReferenceEquals(this, value))
                {
                    throw new ArgumentException("Value cannot be itself.");
                }
                this.value = value;
            }
        }

        /// <summary>
        /// 获取设计提示
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetDesignPrompt(IRunningContext runningContext)
        {
            return Value == null ? null : runningContext.Kernel.Resource.GetString(Value) ?? Value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        internal override string Execute(IRunningContext runningContext, Control control)
        {
            if (Value == null)
            {
                return null;
            }

            return Value.Execute(runningContext, control);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override int GetMoreHashCode()
        {
            return Value == null ? 0 : Value.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cssNameItem"></param>
        /// <returns></returns>
        protected override bool EqualsMore(CssNameItem cssNameItem)
        {
            return Equals(Value, ((CssNameCssNameItem)cssNameItem).Value);
        }
    }
}
