using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件异常封装
    /// </summary>
    public sealed class ControlExceptionWrapper
    {
        private readonly Control control;
        private readonly Exception exception;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <param name="exception"></param>
        internal ControlExceptionWrapper(Control control, Exception exception)
        {
            this.control = control;
            this.exception = exception;
        }

        /// <summary>
        /// 
        /// </summary>
        public Control Control
        {
            get { return control; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Exception Exception
        {
            get { return exception; }
        }
    }
}
