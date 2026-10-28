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

using Ea;
using Ea.Expressive;
using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// AI工具
/// </summary>
[GuidAttribute("6b22a303-8e3e-46d9-bafa-0e603299ba7c")] //03a3226b3e8ed946bafa0e603299ba7c
public abstract class AiTool: PrimaryMetaModelWithDisplayName, ICombIdentified
{
    /// <summary>
    /// 
    /// </summary>
    internal const string META_PATH_ROOT = @"AiTool";

    /// <summary>
    /// 
    /// </summary>
    private static readonly Regex NameRegex = new Regex(@"^[a-zA-Z][_a-zA-Z0-9]+$", RegexOptions.Compiled);

    private Comb id;

    /// <summary>
    /// 
    /// </summary>
    public virtual Comb Id
    {
        get { return id; }
        set
        {
            id = value;
            ClearMetaPath();
        }
    }

    /// <summary>
    /// 函数名（只支持英文和下划线）
    /// </summary>
    public virtual string Name
    {
        get;
        set;
    }

    /// <summary>
    /// 描述
    /// </summary>
    public virtual string Description
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public Comb ModuleId
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public virtual Module Module
    {
        get;
        private set;
    }

    #region 获取Json描述

    /// <summary>
    /// 获取Json描述
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    internal JsonObject GetJsonSchema(IRunningContext runningContext)
    {
        JsonObject json = new JsonObject();
        ProcessJsonSchema(runningContext, json);
        return json;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="root"></param>
    protected virtual void ProcessJsonSchema(IRunningContext runningContext, JsonObject root)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    internal JsonObject GetJsonSchema4Choice(IRunningContext runningContext)
    {
        JsonObject json = new JsonObject();
        ProcessJsonSchema4Choice(runningContext, json);
        return json;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="root"></param>
    protected virtual void ProcessJsonSchema4Choice(IRunningContext runningContext, JsonObject root)
    {
    }

    #endregion

    /// <summary>
    /// 执行工具
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="toolCallJson"></param>
    /// <returns></returns>
    public async Task<string> ExecuteAsync(IRunningContext runningContext, JsonObject toolCallJson)
    {
        return await ExecuteAsyncImpl(runningContext, toolCallJson);
    }

    /// <summary>
    /// 执行工具
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="toolCallJson"></param>
    /// <returns></returns>
    protected abstract Task<string> ExecuteAsyncImpl(IRunningContext runningContext, JsonObject toolCallJson);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        // 所属模块
        if (runningContext.Service<IModuleService>().TryGet(ModuleId, out Module module))
        {
            Module = module;
        }
        else
        {
            Module = Module.Unknow;
        }
    }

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
    /// <param name="name"></param>
    /// <param name="throwIfError"></param>
    /// <returns></returns>
    public static bool CheckName(string name, bool throwIfError)
    {
        if (NameRegex.IsMatch(name))
        {
            return true;
        }

        if (throwIfError)
        {
            throw new ValidatingException("工具名不符合要求，要求：英文字符、_、数字的组合，且英文字符开头！");
        }
        return false;
    }
}
