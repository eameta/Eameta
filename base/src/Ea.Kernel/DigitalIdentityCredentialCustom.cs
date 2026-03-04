using Ea.Customization;
using Ea.Customization.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Ea;

/// <summary>
/// 
/// </summary>
public sealed class DigitalIdentityCredentialCustom : PlainStringCustom
{
    /// <summary>
    /// 对比数据库中的配置文件内容与硬盘上的配置文件内容，如果不一致，则用数据库中的文件替换掉硬盘
    /// </summary>
    /// <param name="runningContext"></param>
    public static bool Compare(IRunningContext runningContext)
    {
        DigitalIdentityCredentialCustom digitalIdentityCredentialCustom;
        if (CustomUtil.TryGet(runningContext, out digitalIdentityCredentialCustom))
        {
            // 对比文件内容并替换
            return FileUtil.MutexCompareAndWrite(runningContext.Kernel.Properties.Credential.FilePath, digitalIdentityCredentialCustom.Value);
        }
        return false;
    }
}
