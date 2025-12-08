using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Customization;
using Ea.Xml;

namespace Ea.Expressive
{
    /// <summary>
    /// 仅用于编辑存储值
    /// </summary>
    public sealed class MetaParameterValue
    {
        /// <summary>
        /// 
        /// </summary>
        public MetaParameterValue()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameterId"></param>
        public MetaParameterValue(Comb parameterId)
        {
            ParameterId = parameterId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb ParameterId
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Value
        {
            get;
            set;
        }
    }
}
