using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace Ea;

/// <summary>
/// 数字身份证书异常
/// </summary>
public class DigitalIdentityCredentialException: EaException
{
    /// <summary>
    /// 数字身份证书异常
    /// </summary>
    /// <param name="message"></param>
    public DigitalIdentityCredentialException(string message) : base(message)
    {
    }

    /// <summary>
    /// 数字身份证书异常
    /// </summary>
    /// <param name="message"></param>
    /// <param name="exception"></param>
    public DigitalIdentityCredentialException(string message, Exception exception)
        : base(message, exception)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="info"></param>
    /// <param name="context"></param>
    protected DigitalIdentityCredentialException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
    }
}
