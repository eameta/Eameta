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
