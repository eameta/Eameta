using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    abstract class AbstractNativeBfieldExpressionShortcutSelect<TF>: AbstractExpressionShortcutSelect where TF: AbstractNativeBfield
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public TF Bfield
        {
            get;
            set;
        }
    }
}
