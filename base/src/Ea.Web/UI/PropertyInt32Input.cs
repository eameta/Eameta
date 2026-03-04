using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyInt32Input<TData>: AbstractPropertyInput<TData, Int32>
    {
        /// <summary>
        /// 
        /// </summary>
        public PropertyInt32Input()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyInt32Input(string propertyName)
            : base(propertyName, HtmlInputType.Text)
        {
        }
    }
}
