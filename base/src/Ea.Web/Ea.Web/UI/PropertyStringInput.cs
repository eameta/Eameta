using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyStringInput<TData>: AbstractPropertyInput<TData, string>
    {
        /// <summary>
        /// 
        /// </summary>
        public PropertyStringInput()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyStringInput(string propertyName) : base(propertyName)
        {
        }
    }
}
