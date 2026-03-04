using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 网址字段
    /// </summary>
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("9ada6c03-4710-4290-bf5e-e5f00c46429d")] //036cda9a10479042bf5ee5f00c46429d
    public sealed class UrlBfield : AbstractTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public const int URL_MAX_LENGTH = 600;
        /// <summary>
        /// 
        /// </summary>
        public const int INITIAL_LENGTH = 64;
    }
}
