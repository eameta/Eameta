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

using Ea.Data;
using Org.BouncyCastle.Asn1.Pkcs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication.Sso
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(SsoClientService), typeof(IBentityService), typeof(IBentitySpecService))]
    internal sealed class SsoClientService: AbstractService
    {
        private SsoClientBentitySpec bentitySpec;
        private Dictionary<Comb, SsoClient> dictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public SsoClient Get(Comb id)
        {
            try
            {
                return dictionary[id];
            }
            catch (KeyNotFoundException ex)
            {
                throw new AuthenticationException(String.Format("找不到标识为{0}的单点登录客户端。", id), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            bentitySpec = BentitySpec.Get<SsoClientBentitySpec>(runningContext);

            dictionary = new Dictionary<Comb, SsoClient>();
            ICriteria criteria = runningContext.Actuator<IDao>()
                .CreateCriteria(bentitySpec.EntityName);
            foreach (Edata data in Inquiry.List(criteria, null))
            {
                SsoClient client = new SsoClient(bentitySpec, data);
                dictionary.Add(client.Id, client);
            }
        }
    }
}
