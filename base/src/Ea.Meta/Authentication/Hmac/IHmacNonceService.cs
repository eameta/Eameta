using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication.Hmac;

/// <summary>
/// 
/// </summary>
public interface IHmacNonceService: IService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="accessKey"></param>
    /// <param name="nonce"></param>
    /// <returns></returns>
    bool CheckNonce(IRunningContext runningContext, Comb accessKey, string nonce);
}
