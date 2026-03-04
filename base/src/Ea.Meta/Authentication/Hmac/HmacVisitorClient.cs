using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Ea.Authentication.Hmac;

/// <summary>
/// 
/// </summary>
public sealed class HmacVisitorClient: AbstractClient
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="ipAddress"></param>
    /// <param name="isLocal"></param>
    public HmacVisitorClient(IPAddress ipAddress, bool isLocal): base(ipAddress, isLocal)
    {
    }
}
