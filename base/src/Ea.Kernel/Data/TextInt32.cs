using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("37667e03-cc2a-456d-be73-a8a821a431c1")] //037e66372acc6d45be73a8a821a431c1
    public class TextInt32
    {
        /// <summary>
        /// 
        /// </summary>
        public string Text
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Value
        {
            get;
            set;
        }
    }
}
