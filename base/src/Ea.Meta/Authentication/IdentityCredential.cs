// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
        public string ClientKey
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
                return AuthenticatingResult.CreateSuccess(identity.LoginableId, identity.LoginName, identity.UserKey, ClientKey);
            }

            return AuthenticatingResult.CreateFailure(Resources.TypeRes_Ea_Authentication_IdentityCredential_NotFoundIdentity);
        }
    }
}
