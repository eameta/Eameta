using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("49d77403-1ca7-4397-9181-003261e0f1b1")] //0374d749a71c97439181003261e0f1b1
    public sealed class DesigningControlInformation
    {
        private readonly Control control;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        public DesigningControlInformation(Control control)
        {
            this.control = control;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb DesignId
        {
            get { return control.DesignId; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Control Control
        {
            get { return control; }
        }
    }
}
