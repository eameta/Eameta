using Ea.Api;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Authentication
{
    /// <summary>
    /// 身份认证结果
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b0d57403-3a6c-4a60-b6db-0db85be772e3")] //0374d5b06c3a604ab6db0db85be772e3
    public sealed class AuthenticatingReturn: ApiReturn<AuthenticatingResult>
    {
    }
}
