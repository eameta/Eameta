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
