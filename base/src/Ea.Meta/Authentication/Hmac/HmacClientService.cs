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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication.Hmac;

/// <summary>
/// 
/// </summary>
[Service(typeof(IHmacClientService), typeof(IBentityService), typeof(IBentitySpecService))]
internal sealed class HmacClientService: AbstractService, IHmacClientService
{
    private HmacClientBentitySpec clientBentitySpec;
    private Dictionary<Comb, HmacClient> accessKey2Clients;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="accessKey"></param>
    /// <returns></returns>
    public HmacClient Get(Comb accessKey)
    {
        return accessKey2Clients[accessKey];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="accessKey"></param>
    /// <returns></returns>
    public bool Contains(Comb accessKey)
    {
        return accessKey2Clients.ContainsKey(accessKey);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void OnStart(IRunningContext runningContext)
    {
        clientBentitySpec = BentitySpec.Get<HmacClientBentitySpec>(runningContext);

        ICriteria criteria = runningContext.Actuator<IDao>()
            .CreateCriteria(clientBentitySpec.EntityName)
            .Add(clientBentitySpec.DisabledBfield.EntityField.BuildEq(false));
        accessKey2Clients = new Dictionary<Comb, HmacClient>();
        foreach(Edata data in criteria.List())
        {
            HmacClient hmacClient = new HmacClient(clientBentitySpec, data);
        }
    }
}
