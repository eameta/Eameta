using Ea.Customization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea;

/// <summary>
/// 
/// </summary>
sealed class DigitalIdentityCredentialPreparation : IDigitalIdentityCredentialPreparation
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    void IKernelPreparation.Execute(IRunningContext runningContext)
    {
        if (DigitalIdentityCredentialCustom.Compare(runningContext))
        {
            throw new KernelPrepareException(false);
        }
    }
}
