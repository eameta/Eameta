using Ea.Customization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea;

/// <summary>
/// 
/// </summary>
public sealed class DigitalIdentityCredentialProperties
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    /// <summary>
    /// 文件名
    /// </summary>
    public const string FILE_NAME = nameof(DigitalIdentityCredential);

    readonly string filePath;
    DigitalIdentityCredential credential;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernelProperties"></param>
    internal DigitalIdentityCredentialProperties(KernelProperties kernelProperties)
    {
        filePath = Path.Combine(kernelProperties.EraConfigDirectory, FILE_NAME);

        // 直接从硬盘上读取数字身份证书
        if (File.Exists(filePath))
        {
            try
            {
                credential = DigitalIdentityCredential.Create(File.ReadAllText(filePath));
            }
            catch(Exception ex)
            {
                // 证书解析出错，用免费证书
                credential = kernelProperties.ConfigurationSection.Designable ? DigitalIdentityCredential.CreateTrial() : DigitalIdentityCredential.CreateFree();
                credential.Exception = ex;
                Logger.Error($"平台证书解析出错", ex);
            }
        }
        else
        {
            // 暂时用免费证书
            credential = kernelProperties.ConfigurationSection.Designable ? DigitalIdentityCredential.CreateTrial() : DigitalIdentityCredential.CreateFree();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public string FilePath
    {
        get => filePath;
    }

    /// <summary>
    /// 
    /// </summary>
    public DigitalIdentityCredential Credential
    {
        get => credential;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="content"></param>
    public void Register(IRunningContext runningContext, string content)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckEmpty(nameof(content), content);

        DigitalIdentityCredential dic = DigitalIdentityCredential.Create(content);

        // 保存到数据中
        DigitalIdentityCredentialCustom custom = new DigitalIdentityCredentialCustom();
        custom.Value = content;
        ICommand command = runningContext.Service<ICustomService>().CreateSetCommand(custom);
        runningContext.Transact(command);

        File.WriteAllText(FilePath, content);

        credential = dic;
    }
}
