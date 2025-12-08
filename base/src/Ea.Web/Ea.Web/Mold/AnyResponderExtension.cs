using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("bbd37403-755d-4310-817e-e1a76579b2f7")] //0374d3bb5d751043817ee1a76579b2f7
    public sealed class AnyResponderExtension : WebFormResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public AnyResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="responderId"></param>
        public AnyResponderExtension(Kernel kernel, Comb responderId) : base(kernel, typeof(Any), responderId)
        {
        }
    }
}
