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

using Ea.Authorization;
using Ea.Data;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("950e9603-dc0b-44d7-81b0-b43660c7a687")] //03960e950bdcd74481b0b43660c7a687
    public sealed class EnsureIdentityAction : Acting.Action
    {
        private ExpressionResource expressionResource;

        /// <summary>
        /// 登录账号主键表达式
        /// </summary>
        public Expression LoginableId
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
        public Expression AppendixKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataItemResource IdentityId
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);
            IdentityId = DataItemResource.Create<Comb>(false, Id, nameof(IdentityId))
                .AddDisplayName(runningContext.Resource.GetPropertyString<EnsureIdentityAction>(nameof(IdentityId)));
            expressionResource = new ExpressionResource(base.ExpressionResource);
            expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, null, new string[] { nameof(IdentityId) }));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Comb loginableId = LoginableId.Evaluate<Comb>(runningContext, expressionContext);
            IClient client = ClientManager.GetInstance(runningContext.Kernel).Get(ClientKey);
            string appendixKey = AppendixKey.Evaluate<string>(runningContext, expressionContext);

            Identity identity = runningContext.Service<IIdentityService>()
                .Login(runningContext, loginableId, client, appendixKey, true, false, Principal.Current.Identity.Ip, false);

            expressionContext = new ExpressionContext(expressionContext, ExpressionResource);
            expressionContext.Parameters.Set(IdentityId.GlobalName, identity.Id);
            ExecuteChildrenImpl(runningContext, expressionContext);
        }
    }
}
