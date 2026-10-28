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
using Ea.Data.Command;
using Org.BouncyCastle.Asn1.Pkcs;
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
[Service(typeof(IHmacNonceService), typeof(IBentityService), typeof(IBentitySpecService))]
internal sealed class HmacNonceService: AbstractService, IHmacNonceService
{
    private HmacNonceBentitySpec nonceBentitySpec;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="accessKey"></param>
    /// <param name="nonce"></param>
    /// <returns></returns>
    public bool CheckNonce(IRunningContext runningContext, Comb accessKey, string nonce)
    {
        ICriteria criteria = runningContext.Actuator<IDao>()
            .CreateCriteria(nonceBentitySpec.EntityName)
            .Add(nonceBentitySpec.AccessKeyBfield.EntityField.BuildEq(accessKey))
            .Add(nonceBentitySpec.NonceBfield.EntityField.BuildEq(nonce));
        if (criteria.Exists())
        {
            return false;
        }

        Edata data = nonceBentitySpec.Bentity.CreateNew(runningContext);
        data[nonceBentitySpec.AccessKeyBfield.EntityField.Name] = accessKey;
        data[nonceBentitySpec.NonceBfield.EntityField.Name] = nonce;
        data[nonceBentitySpec.CreatingAtBfield.EntityField.Name] = DateTime.Now;
        runningContext.Actuator<IDao>().Save(data);

        return true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void OnStart(IRunningContext runningContext)
    {
        nonceBentitySpec = BentitySpec.Get<HmacNonceBentitySpec>(runningContext);
    }
}
