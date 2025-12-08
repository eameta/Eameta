using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IExpressionContextIdentifiedProvider : IExpressionContextProvider
    {
        /// <summary>
        /// 
        /// </summary>
        string Key { get; }
    }
}
