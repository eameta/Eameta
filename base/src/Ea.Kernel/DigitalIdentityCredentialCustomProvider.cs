using Ea.Customization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea;

/// <summary>
/// 
/// </summary>
sealed class DigitalIdentityCredentialCustomProvider : CustomProvider<DigitalIdentityCredentialCustom>
{
    /// <summary>
    /// 
    /// </summary>
    public DigitalIdentityCredentialCustomProvider() : base(DigitalIdentityCredential.CustomPath, CustomItemRange.Self)
    {
    }
}
