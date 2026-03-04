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
    [GuidAttribute("6d859d03-dece-48ce-8f7b-00c45090c536")] //039d856dcedece488f7b00c45090c536
    public sealed class DashboardResponderExtension : WebFormResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public DashboardResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="responderId"></param>
        public DashboardResponderExtension(Kernel kernel, Comb responderId) : base(kernel, typeof(Dashboard), responderId)
        {
        }
    }
}
