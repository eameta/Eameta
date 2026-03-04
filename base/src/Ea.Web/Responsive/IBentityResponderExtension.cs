using Ea.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBentityResponderExtension : IEntityResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        Bentity Bentity{ get; }
    }
}
