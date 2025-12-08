using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyStringTextArea<TData>: AbstractPropertyTextArea<TData, string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyStringTextArea(string propertyName)
            : base(propertyName)
        {
        }
    }
}
