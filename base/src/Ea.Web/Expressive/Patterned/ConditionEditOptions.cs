using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ConditionEditOptions
    {
        private readonly string handlerName;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handlerName"></param>
        public ConditionEditOptions(string handlerName)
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
