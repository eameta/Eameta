using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication.Hmac;

/// <summary>
/// 
/// </summary>
public interface IHmacClientService: IService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="accessKey"></param>
    /// <returns></returns>
    HmacClient Get(Comb accessKey);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="accessKey"></param>
    /// <returns></returns>
    bool Contains(Comb accessKey);
}
