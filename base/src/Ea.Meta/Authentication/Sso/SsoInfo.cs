using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication.Sso
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("27469303-c2cb-48f0-b23b-f51b4ceb68c6")] //03934627cbc2f048b23bf51b4ceb68c6
    public sealed class SsoInfo
    {
        /// <summary>
        /// Identity
        /// </summary>
        public Comb IdentityId
        {
            get;
            set;
        }

        /// <summary>
        /// Logable
        /// </summary>
        public Comb LoginableId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string LoginName
        {
            get;
            set;
        }

        /// <summary>
        /// UserKey
        /// </summary>
        public DataKey UserKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SsoId
        {
            get;
            set;
        }
    }
}
