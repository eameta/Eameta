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
using Ea.Data.Source;
using Ea.Expressive;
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
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("9e51a103-0054-455a-9454-be079418b01f")] //03a1519e54005a459454be079418b01f
public abstract class AiFuncTool: AiTool, IMetaModelEasyExpressionResource
{
    private AiFuncToolArgCollection args;
    private ExpressionResource expressionResource;

    /// <summary>
    /// 函数名
    /// </summary>
    public override string Name { get => base.Name; set => base.Name = value; }

    /// <summary>
    /// 
    /// </summary>
    public AiFuncToolArgCollection Args
    {
        get => args ??= new AiFuncToolArgCollection(this);
    }

    /// <summary>
    /// 
    /// </summary>
    public override ExpressionResource ExpressionResource => expressionResource;

    #region Json架构描述

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="root"></param>
    protected override sealed void ProcessJsonSchema(IRunningContext runningContext, JsonDictionary root)
    {
        base.ProcessJsonSchema(runningContext, root);

        root.Add("type", "function");
        JsonDictionary funcJson = new JsonDictionary();
        root.Add("function", funcJson);
        ProcessFunctionJsonSchema(runningContext, funcJson);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="funcJson"></param>
    protected virtual void ProcessFunctionJsonSchema(IRunningContext runningContext, JsonDictionary funcJson)
    {
        funcJson.Add("name", Name)
            .Add("description", Description);

        JsonDictionary parametersJson = new JsonDictionary();
        funcJson.Add("parameters", parametersJson);
        parametersJson.Add("type", "object");

        JsonDictionary propertiesJson = new JsonDictionary();
        parametersJson.Add("properties", propertiesJson);
        JsonArray requiredJson = new JsonArray();

        foreach(var arg in Args)
        {
            propertiesJson.Add(arg.Name, arg.GetJsonSchema(runningContext));
            if (arg.Required)
            {
                requiredJson.Add(arg.Name);
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="root"></param>
    protected override void ProcessJsonSchema4Choice(IRunningContext runningContext, JsonDictionary root)
    {
        base.ProcessJsonSchema4Choice(runningContext, root);

        root.Add("type", "function");
        JsonDictionary funcJson = new JsonDictionary();
        root.Add("function", funcJson);
        funcJson.Add("name", Name);
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="toolCallJson"></param>
    /// <returns></returns>
    protected override sealed async Task<string> ExecuteAsyncImpl(IRunningContext runningContext, JsonDictionary toolCallJson)
    {
        JsonDictionary functionCallJson = toolCallJson.Get<JsonDictionary>("function");
        if (functionCallJson.Contains("arguments"))
        {
            string arguments = functionCallJson.GetValue<string>("arguments");
            return await ExecuteFunction(runningContext, JsonObject.Deserialize(arguments).As<JsonDictionary>());
        }
        else
        {
            return await ExecuteFunction(runningContext, new JsonDictionary());
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="arguments"></param>
    /// <returns></returns>
    protected abstract Task<string> ExecuteFunction(IRunningContext runningContext, JsonDictionary arguments);

    #region 初始化

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        Args.InternalInitialize(runningContext);

        expressionResource = new ExpressionResource(base.ExpressionResource);
        expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext));
    }

    #endregion

    #region IMetaModelEasyExpressionResource 成员

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator<DataItemResource> IMetaModelEasyExpressionResource.GetDataItemResourceEnumerator()
    {
        return Args.GetDataItemResource();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="aliasOrGlobalName"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    bool IMetaModelEasyExpressionResource.TryGetDataItemResource(string aliasOrGlobalName, out DataItemResource value)
    {
        return Args.TryGetDataItemResource(aliasOrGlobalName, out value);
    }

    #endregion
}
