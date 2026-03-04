using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication
{
    /// <summary>
    /// 身份凭证集，用于身份验证
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("44787603-f618-49d3-b562-050004d03562")] //0376784418f6d349b562050004d03562
    public sealed class Credentials
    {
        /// <summary>
        /// 
        /// </summary>
        public ICredential[] Items
        {
            get;
            set;
        }
    }
}
