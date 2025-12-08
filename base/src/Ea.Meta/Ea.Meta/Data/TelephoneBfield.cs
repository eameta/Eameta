using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 电话号码字段
    /// </summary>
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("9bd77403-f701-4a56-bf7e-873588611c58")] //0374d79b01f7564abf7e873588611c58
    public sealed class TelephoneBfield : AbstractTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public new const int MAX_LENGTH = 20;

        /// <summary>
        /// 
        /// </summary>
        public const int MIN_LENGTH = 6;
    }
}
