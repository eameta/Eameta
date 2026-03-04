using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ButtonEventArgs: EventArgs
    {
        private string argument;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argument"></param>
        public ButtonEventArgs( string argument )
        {
            this.argument = argument;
        }

        /// <summary>
        /// ²ÎÊý
        /// </summary>
        public string Argument
        {
            get { return argument; }
        }
    }
}
