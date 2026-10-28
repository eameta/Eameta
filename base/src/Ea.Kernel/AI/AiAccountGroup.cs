// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// AI账号组，智能体或步骤可以指定账号组，具体的账号用用户后期绑定。
/// </summary>
[XmlSerializable]
[GuidAttribute("1374a003-b6ad-4d36-a76f-e1b4f3df512e")] //03a07413adb6364da76fe1b4f3df512e
public sealed class AiAccountGroup : PrimaryMetaModelWithCombIdentified, IMetaModelDisplayName
{
    /// <summary>
    /// 
    /// </summary>
    internal const string META_PATH_ROOT = "AiAccountGroup";

    /// <summary>
    /// 默认AI账号组，智能体或步骤未指定账号组时使用。
    /// </summary>
    public static readonly AiAccountGroup Default = new AiAccountGroup(true);

    private MetaMultilingualText displayName;

    /// <summary>
    /// 
    /// </summary>
    public AiAccountGroup()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="isDefault"></param>
    private AiAccountGroup(bool isDefault)
    {
        IsDefault = isDefault;
        displayName = new MetaMultilingualText(delegate (IRunningContext runningContext, CultureInfo culture) { return Resources.ResourceManager.GetString(nameof(Resources.TypeRes_Ea_AI_AiAccountGroup_Default), culture); });
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public bool IsDefault
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public MetaMultilingualText DisplayName
    {
        get { return displayName ??= new MetaMultilingualText(this); }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    public AiAccount GetAccount(IRunningContext runningContext)
    {
        return runningContext.Service<IAiAccountService>().GetAccount(runningContext, this);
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

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void OnSetting(IRunningContext runningContext)
    {
        if (IsDefault)
        {
            throw new NotSupportedException();
        }
    }

    #endregion
}
