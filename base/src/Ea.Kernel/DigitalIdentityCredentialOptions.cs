using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea;

/// <summary>
/// 数字身份证书选项
/// </summary>
[Flags]
public enum DigitalIdentityCredentialOptions
{
    /// <summary>
    /// 无
    /// </summary>
    None = 0,
    /// <summary>
    /// 隐藏版权
    /// </summary>
    HideCopyright = 0x1
}
