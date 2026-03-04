using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyDecimalInput<TData>: AbstractPropertyInput<TData, decimal>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyDecimalInput(string propertyName)
            : base(propertyName, HtmlInputType.Number)
        {
        }
    }
}
