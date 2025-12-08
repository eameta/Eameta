using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyInt32ArrayInput<TData>: AbstractPropertyInput<TData, Int32[]>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyInt32ArrayInput(string propertyName)
            : base(propertyName, HtmlInputType.Text)
        {
        }
    }
}
