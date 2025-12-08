using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authentication
{
    /// <summary>
    /// 身份证书
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("93d77403-4af0-457c-bc41-e9c0427ab223")] //0374d793f04a7c45bc41e9c0427ab223
    public sealed class IdentityCredential: AbstractPrimaryCredential
    {
        /// <summary>
        /// 身份标识
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string IpAddress
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsLocal
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override AuthenticatingResult Authenticate(IRunningContext runningContext)
        {
            Identity identity;
            if (runningContext.Service<IIdentityService>().TryGet(runningContext, Id, out identity))
            {
                return AuthenticatingResult.CreateSuccess(identity.LoginableId, identity.LoginName, identity.UserKey);
            }

            return AuthenticatingResult.CreateFailure(Resources.TypeRes_Ea_Authentication_IdentityCredential_NotFoundIdentity);
        }
    }
}
