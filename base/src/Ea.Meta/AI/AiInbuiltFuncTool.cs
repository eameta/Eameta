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

using Ea.Data;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Json;
using Ea.Text;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// 内置函数工具基类
/// </summary>
public abstract class AiInbuiltFuncTool: AiFuncTool
{
    private Comb? id;
    private string name;
    private MetaMultilingualText displayName;
    private string description;

    /// <summary>
    /// 
    /// </summary>
    public override sealed Comb Id
    {
        get
        {
            return id ??= Util.GetTypeFixedId(GetType());
        }
        set { }
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override sealed string Name
    {
        get => name ??= BuildName();
        set { }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private string BuildName()
    {
        string typeName = GetType().Name;
        if (typeName.StartsWith(nameof(AiInbuiltFuncTool)))
        {
            typeName = typeName.Substring(nameof(AiInbuiltFuncTool).Length);
        }

        StringBuilder builder = new StringBuilder(typeName.Length + 4);
        foreach (char chr in typeName)
        {
            builder.Append(chr);
        }
        return builder.ToString();
    }

    /// <summary>
    /// 
    /// </summary>
    public override MetaMultilingualText DisplayName => displayName;

    /// <summary>
    /// 
    /// </summary>
    public override Module Module => Module.Unknow;

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override string Description
    {
        get => description;
        set { }
    }

    /// <summary>
    /// 
    /// </summary>
    public override sealed bool IsMetaModel => false;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        displayName = new MetaMultilingualText((rc, cultureInfo) => rc.GetString(GetType()));
        description = runningContext.Kernel.Resource.GetDetail(GetType());
    }
}
