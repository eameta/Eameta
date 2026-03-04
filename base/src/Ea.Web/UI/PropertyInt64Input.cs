using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyInt64Input<TData>: AbstractPropertyInput<TData, Int64>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyInt64Input(string propertyName)
            : base(propertyName, HtmlInputType.Number)
        {
        }
    }
}
