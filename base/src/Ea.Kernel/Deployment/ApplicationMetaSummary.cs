using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Deployment
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ba6a6f03-ee71-4b30-bc8d-fa45e36d7b37")] //036f6aba71ee304bbc8dfa45e36d7b37
    public sealed class ApplicationMetaSummary
    {
        /// <summary>
        /// 数量
        /// </summary>
        public int Count
        {
            get;
            set;
        }

        /// <summary>
        /// 版本
        /// </summary>
        public long Version
        {
            get;
            set;
        }
    }
}
