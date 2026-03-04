using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
// ReSharper disable InconsistentNaming
    public sealed class PropertyIpAddressInput<TData>: AbstractPropertyInput<TData, IPAddress>
// ReSharper restore InconsistentNaming
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyIpAddressInput(string propertyName)
            : base(propertyName)
        {
        }
    }
}
