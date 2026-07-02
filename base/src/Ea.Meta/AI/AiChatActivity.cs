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

using Ea.Expressive;
using Ea.Json;
using Ea.Text;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// AI对话补全步骤
/// </summary>
[XmlSerializable]
[GuidAttribute("5a73a003-ea67-4f5c-b090-f4f08fee0bd3")] //03a0735a67ea5c4fb090f4f08fee0bd3
public sealed class AiChatActivity: AiActivity
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    private TextBuilding systemInput;
    private TextBuilding userInput;

    /// <summary>
    /// 温度（取值范围0.0-2.0）低值确定性高，生成的文本更稳定；高值随机性增加，生成的文本更丰富多样，但可能不太连贯。
    /// </summary>
    [XmlIgnoreValue(0.8d)]
    public double Temperature
    {
        get; set;
    } = 0.8d;

    /// <summary>
    /// 核采样（0.0-1.0），低值 (如 0.1): 只保留少数几个最高概率的词，输出非常保守和确定；高值 (如 0.9-1.0): 保留更多候选词，包括一些概率较低的词，从而增加了输出的多样性和创造性。
    /// </summary>
    [XmlIgnoreValue(0.9d)]
    public double TopP
    {
        get; set;
    } = 0.9d;

    /// <summary>
    /// 最大生成长度
    /// </summary>
    [XmlIgnoreValue(0)]
    public int MaxTokens
    {
        get;
        set;
    }

    /// <summary>
    /// 开启思考模式
    /// </summary>
    [XmlIgnoreValue(false)]
    public bool ThinkingEnable
    {
        get;
        set;
    }

    /// <summary>
    /// 响应格式
    /// </summary>
    [XmlIgnoreValue(ResponseFormat.Text)]
    public ResponseFormat ResponseFormat
    {
        get;
        set;
    } = ResponseFormat.Text;

    /// <summary>
    /// 停止词
    /// </summary>
    public string[] Stop
    {
        get;
        set;
    }

    #region 系统提示词

    /// <summary>
    /// 系统提示词
    /// </summary>
    public TextBuilding SystemInput
    {
        get => systemInput ?? SetSystemInput(new TextBuilding());
        set => SetSystemInput(value);
    }

    /// <summary>
    /// 系统提示词
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private TextBuilding SetSystemInput(TextBuilding value)
    {
        systemInput = value;
        if (value != null)
        {
            value.SetParentMetaModel(this);
            value.PropertyName = nameof(SystemInput);
        }
        return systemInput;
    }

    #endregion

    /// <summary>
    /// 插入历史会话
    /// </summary>
    public bool EnableHistoryChat
    {
        get;
        set;
    }

    #region 用户输入

    /// <summary>
    /// 用户输入
    /// </summary>
    public TextBuilding UserInput
    {
        get => userInput ?? SetUserInput(new TextBuilding());
        set => SetUserInput(value);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private TextBuilding SetUserInput(TextBuilding value)
    {
        userInput = value;
        if (value != null)
        {
            value.SetParentMetaModel(this);
            value.PropertyName = nameof(UserInput);
        }
        return userInput;
    }

    #endregion

    /// <summary>
    /// 必须调用的工具（函数），可以为空
    /// </summary>
    public Comb RequiredTool
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void InitializeSelf(IRunningContext runningContext)
    {
        base.InitializeSelf(runningContext);

        SystemInput.Initialize(runningContext);
        UserInput.Initialize(runningContext);
    }

    #region 调用AI的API

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    protected override async Task InvokeApiAsync(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        AiAccount account = Parent.AccountGroup.GetAccount(runningContext);

        JsonDictionary requestObject = new JsonDictionary()
            .Add("model", account.Model)
            .Add("temperature", new JsonValue(Temperature, true))
            .Add("top_p", new JsonValue(TopP, true));

        // 思考模式
        requestObject.Add("thinking", new JsonDictionary().Add("type", ThinkingEnable ? "enabled" : "disabled"));

        // 
        if (MaxTokens > 0)
        {
            requestObject.Add("max_tokens", MaxTokens);
        }

        // 停止词
        if (Stop != null && Stop.Length > 0)
        {
            if (Stop.Length == 1)
            {
                requestObject.Add("stop", Stop[0]);
            }
            else
            {
                requestObject.Add("stop", new JsonArray().AddRange(Stop));
            }
        }

        // 本次对话消息
        JsonArray messages = new JsonArray();
        requestObject.Add("messages", messages);

        // 获取或创建历史对话消息
        JsonArray historyMessages;
        if (expressionContext.Parameters.TryGet(runningContext, Parent.HistoryMessages.GlobalName, out object historyChats))
        {
            historyMessages = (JsonArray)historyChats;
        }
        else
        {
            // 新对话
            historyMessages = new JsonArray();
            expressionContext.Parameters.SetOriginal(Parent.HistoryMessages.GlobalName, historyMessages);
        }

        // 插入历史对话消息（包括历史的系统提示词）
        if (EnableHistoryChat)
        {
            foreach (var historyMessage in historyMessages)
            {
                messages.Add(historyMessage);
            }
        }
        else
        {
            // 系统提示词
            string systemInput = SystemInput.Build(runningContext, expressionContext);
            if (!string.IsNullOrEmpty(systemInput))
            {
                JsonDictionary systemMessage = new JsonDictionary().Add("role", "system").Add("content", systemInput);
                messages.Add(systemMessage);
                historyMessages.Add(systemMessage);
            }
        }

        // 本轮用户输入及用户消息
        string userInput = UserInput.Build(runningContext, expressionContext);
        if (!string.IsNullOrEmpty(userInput))
        {
            JsonDictionary userMessage = new JsonDictionary().Add("role", "user").Add("content", userInput);
            messages.Add(userMessage);
            historyMessages.Add(userMessage);
        }

        // 加入工具
        AddTools(runningContext, requestObject);

        // 请求
        HttpRequestMessage request = new HttpRequestMessage();
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", account.ApiKey);

        request.Method = HttpMethod.Post;
        request.RequestUri = new Uri(account.Url, UriKind.RelativeOrAbsolute);
        request.Content = new StringContent(requestObject.ToString(), Encoding.UTF8, "application/json");

        JsonDictionary response = await Post(runningContext, request, requestObject);

        // 分析结果
        JsonArray choices = response.Get<JsonArray>("choices");
        expressionContext.Parameters.Set(Parent.AiChoices.GlobalName, choices);
        // 默认取第一个
        JsonDictionary firstChoice = choices[0].As<JsonDictionary>();
        expressionContext.Parameters.Set(Parent.AiFirstChoice.GlobalName, firstChoice);
        JsonDictionary aiMessage = firstChoice.Get<JsonDictionary>("message");
        expressionContext.Parameters.Set(Parent.AiOutput.GlobalName, aiMessage.GetValue<string>("content"));

        // 将本轮AI消息插入历史消息
        historyMessages.Add(aiMessage);

        // 用量信息
        if (response.TryGet("usage", out JsonDictionary usageObject))
        {
            expressionContext.Parameters.SetOriginal(Parent.Usage.GlobalName, usageObject);
        }

        // 工具调用
        if (aiMessage.Contains("tool_calls"))
        {
            JsonArray toolCallResults = await InvokeToolCalls(runningContext, aiMessage.Get<JsonArray>("tool_calls"));
            expressionContext.Parameters.SetOriginal(Parent.AiOutputToolCalls.GlobalName, toolCallResults);

            // 再插入本轮工具调用结果插入历史消息
            foreach(var toolCallResult in toolCallResults)
            {
                historyMessages.Add(toolCallResult);
            }
        }

        if (AfterApi != null && !AfterApi.IsEmpty)
        {
            await AfterApi.ExecuteAsync(runningContext, expressionContext);
        }
    }

    #region 加入工具

    /// <summary>
    /// 加入工具
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="requestObject"></param>
    private void AddTools(IRunningContext runningContext, JsonDictionary requestObject)
    {
        if (RequiredTool.IsEmpty)
        {
            return;
        }

        JsonArray toolsJson = new JsonArray();
        requestObject.Add("tools", toolsJson);

        AiTool requiredTool = runningContext.Service<IAiToolService>().Get(RequiredTool);
        toolsJson.Add(requiredTool.GetJsonSchema(runningContext));

        requestObject.Add("tool_choice", requiredTool.GetJsonSchema4Choice(runningContext));
    }

    #endregion

    #region 提交请求

    /// <summary>
    /// 提交请求
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="requestMessage"></param>
    /// <param name="requestObject"></param>
    /// <returns></returns>
    private async Task<JsonDictionary> Post(IRunningContext runningContext, HttpRequestMessage requestMessage, JsonDictionary requestObject)
    {
        HttpClient httpClient = runningContext.Kernel.CreateHttpClient();

        // 发起请求
        try
        {
            using HttpResponseMessage response = await httpClient.SendAsync(requestMessage, HttpCompletionOption.ResponseHeadersRead);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                // 请求失败，抛出异常
                Logger.Error(@$"HTTP {requestMessage.Method} {requestMessage.RequestUri} {(int)response.StatusCode} {response.ReasonPhrase}:
{requestObject}

===

{responseText}");
                throw new EaException($"HTTP {(int)response.StatusCode} {response.ReasonPhrase}: {responseText}");
            }

            Logger.Info(@$"HTTP {requestMessage.Method} {requestMessage.RequestUri} {(int)response.StatusCode} {response.ReasonPhrase}:
{requestObject}

===

{responseText}");
            //Logger.Info(responseText);
            return JsonObject.Deserialize(responseText).As<JsonDictionary>();
        }
        catch (HttpRequestException ex)
        {
            throw new EaException($"HTTP {(int?)ex.StatusCode}: {ex.Message}", ex);
        }
    }

    #endregion

    #region 调用工具

    /// <summary>
    /// 调用工具集
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="toolCallsJson"></param>
    /// <returns></returns>
    private async Task<JsonArray> InvokeToolCalls(IRunningContext runningContext, JsonArray toolCallsJson)
    {
        JsonArray resultsJson = new JsonArray();
        foreach (JsonDictionary toolCallJson in toolCallsJson)
        {
            resultsJson.Add(await InvokeToolCall(runningContext, toolCallJson));
        }
        return resultsJson;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="toolCallJson"></param>
    /// <returns></returns>
    private async Task<JsonDictionary> InvokeToolCall(IRunningContext runningContext, JsonDictionary toolCallJson)
    {
        string id = toolCallJson.GetValue<string>("id");
        string type = toolCallJson.GetValue<string>("type");
        string name;
        switch (type)
        {
            case "function":
                name = toolCallJson.Get<JsonDictionary>("function").GetValue<string>("name");
                break;

            default:
                throw new NotSupportedException($"不支持工具类型{type}");
        }

        AiTool tool = runningContext.Service<IAiToolService>().Get(name);

        JsonDictionary resultJson = new JsonDictionary();
        resultJson.Add("role", "tool")
            .Add("tool_call_id", id);
        resultJson.Add("content", await tool.ExecuteAsync(runningContext, toolCallJson));

        return resultJson;
    }

    #endregion

    #endregion
}
