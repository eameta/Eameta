using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyStringArrayInput<TData>: AbstractPropertyInput<TData, string[]>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyStringArrayInput(string propertyName) : base(propertyName)
        {
        }
    }
}
