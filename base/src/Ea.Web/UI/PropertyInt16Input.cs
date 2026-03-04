using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyInt16Input<TData>: AbstractPropertyInput<TData, Int16>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyInt16Input(string propertyName)
            : base(propertyName, HtmlInputType.Number)
        {
        }
    }
}
