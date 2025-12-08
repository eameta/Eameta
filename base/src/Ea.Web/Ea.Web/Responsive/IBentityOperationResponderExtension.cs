using Ea.Data;
using Ea.Data.Operational;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBentityOperationResponderExtension : IBentityResponderExtension, IOperationResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        BentityOperation BentityOperation { get; }
    }
}
