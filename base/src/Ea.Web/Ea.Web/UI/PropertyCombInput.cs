using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyCombInput<TData>: AbstractPropertyInput<TData, Comb>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyCombInput(string propertyName)
            : base(propertyName, HtmlInputType.Text)
        {
        }
    }
}
