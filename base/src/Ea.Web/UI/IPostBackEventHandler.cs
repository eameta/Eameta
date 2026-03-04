using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPostBackEventHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        void RaisePostBackEvent( string eventArgument );
    }
}
