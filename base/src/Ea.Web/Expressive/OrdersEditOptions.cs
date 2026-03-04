using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class OrdersEditOptions
    {
        private readonly string handlerName;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handlerName"></param>
        public OrdersEditOptions(string handlerName)
        {
            this.handlerName = handlerName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string HandlerName
        {
            get { return handlerName; }
        }
    }
}
