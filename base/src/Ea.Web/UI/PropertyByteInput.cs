using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyByteInput<TData>: AbstractPropertyInput<TData, Byte>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyByteInput(string propertyName)
            : base(propertyName, HtmlInputType.Number)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public byte? Min
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public byte? Max
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (Min != null)
            {
                AddAttribute("min", Min.Value.ToString());
            }

            if (Max != null)
            {
                AddAttribute("max", Max.Value.ToString());
            }
        }
    }
}
