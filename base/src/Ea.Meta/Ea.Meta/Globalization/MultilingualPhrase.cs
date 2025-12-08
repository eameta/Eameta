using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Ea.Authorization;
using Ea.Collections;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Globalization;

/// <summary>
/// 多语言文字
/// </summary>
[MetaModelRequires(typeof(Module))]
[XmlSerializable]
[Guid("d4379d03-a381-4ac1-a48b-4c74c9ef966c")] //039d37d481a3c14aa48b4c74c9ef966c
public sealed class MultilingualPhrase : PrimaryMetaModelWithDisplayNameCombIdentified
{
    /// <summary>
    /// 
    /// </summary>
    internal const string META_PATH_ROOT = nameof(MultilingualPhrase);

    /// <summary>
    /// 所属模块
    /// </summary>
    public Comb ModuleId
    {
        get;
        set;
    }

    /// <summary>
    /// 所属模块
    /// </summary>
    public Module Module
    {
        get;
        private set;
    }

    /// <summary>
    /// 多行文本
    /// </summary>
    [XmlIgnoreValue(false)]
    public bool IsMultipleLine
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        if (!ModuleId.IsEmpty && runningContext.Service<IModuleService>().TryGet(ModuleId, out Module module))
        {
            Module = module;
        }
        else
        {
            Module = Module.Unknow;
        }
    }

    #region 模型相关方法

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override string BuildMetaPath()
    {
        return MetaUtil.Combine(META_PATH_ROOT, Plain.Serialize(Id));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
    {
        return DisplayName.Get(runningContext) ?? base.InnerGetDesigningDisplayName(runningContext);
    }

    #endregion
}