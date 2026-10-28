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

using Ea.Acting;
using Ea.Data;
using Ea.Expressive;
using Ea.FileStoring;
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
    private FileSet userFiles;
    private ActionSet afterToolInvoked;
    private ExpressionResource afterToolInvokedExpressionResource;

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

    #region 用户文件

    /// <summary>
    /// 用户文件（作为文件内容片段随用户消息一起提交）
    /// </summary>
    public FileSet UserFiles
    {
        get => userFiles ?? SetUserFiles(new FileSet());
        set => SetUserFiles(value);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private FileSet SetUserFiles(FileSet value)
    {
        userFiles = value;
        if (value != null)
        {
            value.SetParentMetaModel(this);
            value.PropertyName = nameof(UserFiles);
        }
        return userFiles;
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
    public Comb[] Tools
    {
        get;
        set;
    }

    /// <summary>
    /// 工具调用后动作集
    /// </summary>
    public ActionSet AfterToolInvoked
    {
        get { return afterToolInvoked ?? SetAfterToolInvoked(new ActionSet()); }
        set
        {
            SetAfterToolInvoked(value);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private ActionSet SetAfterToolInvoked(ActionSet value)
    {
        if (value != null)
        {
            value.SetParentMetaModel(this);
            value.PropertyName = nameof(AfterToolInvoked);
            value.IsAsync = true;
            value.ParentExpressionResourceHandler = () => AfterToolInvokedExpressionResource;
        }
        return afterToolInvoked = value;
    }

    /// <summary>
    /// 工具调用信息（JSON格式）
    /// </summary>
    public DataItemResource ToolInvoke
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public ExpressionResource AfterToolInvokedExpressionResource
    {
        get => afterToolInvokedExpressionResource;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="segments"></param>
    protected override void AddDesigningPromptSegments(IRunningContext runningContext, List<string> segments)
    {
        base.AddDesigningPromptSegments(runningContext, segments);

        if (!RequiredTool.IsEmpty)
        {
            if (runningContext.Service<IAiToolService>().TryGet(RequiredTool, out AiTool requiredTool))
            {
                segments.Add($"必选工具：{requiredTool.DisplayName.Get(runningContext) ?? requiredTool.Name}");
            }
        }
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
        UserFiles.Initialize(runningContext);

        ToolInvoke = DataItemResource.Create<JsonObject>(false, Id, nameof(ToolInvoke)).AddDisplayName("工具调用");

        afterToolInvokedExpressionResource = new ExpressionResource(ExpressionResource);
        afterToolInvokedExpressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, null, new string[] {
            nameof(ToolInvoke)
        }));
        AfterToolInvoked.Initialize(runningContext);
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

        JsonObject requestObject = new JsonObject()
            .AddValue("model", account.Model)
            .Add("temperature", new JsonValue(Temperature, true))
            .Add("top_p", new JsonValue(TopP, true));

        // 思考模式
        requestObject.Add("thinking", new JsonObject().AddValue("type", ThinkingEnable ? "enabled" : "disabled"));

        // 
        if (MaxTokens > 0)
        {
            requestObject.AddValue("max_tokens", MaxTokens);
        }

        // 停止词
        if (Stop != null && Stop.Length > 0)
        {
            if (Stop.Length == 1)
            {
                requestObject.AddValue("stop", Stop[0]);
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
                JsonObject systemMessage = new JsonObject().AddValue("role", "system").AddValue("content", systemInput);
                messages.Add(systemMessage);
                historyMessages.Add(systemMessage);
            }
        }

        // 本轮用户输入及用户消息
        string userInput = UserInput.Build(runningContext, expressionContext);
        IReadOnlyList<FileContent> userFiles = UserFiles.GetContents(runningContext, expressionContext);
        JsonNode userContent = AiContentPart.CreateUserContent(userInput, userFiles);
        if (userContent != null)
        {
            JsonObject userMessage = new JsonObject().AddValue("role", "user").Add("content", userContent);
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
        request.Content = new StringContent(requestObject.ToJsonString(), Encoding.UTF8, "application/json");

        JsonObject response = await Post(runningContext, request, requestObject);

        // 分析结果
        JsonArray choices = response.Get<JsonArray>("choices");
        expressionContext.Parameters.Set(Parent.AiChoices.GlobalName, choices);
        // 默认取第一个
        JsonObject firstChoice = choices[0].AsObject();
        expressionContext.Parameters.Set(Parent.AiFirstChoice.GlobalName, firstChoice);
        JsonObject aiMessage = firstChoice.Get<JsonObject>("message");
        expressionContext.Parameters.Set(Parent.AiOutput.GlobalName, aiMessage.GetValue<string>("content"));

        // 将本轮AI消息插入历史消息
        historyMessages.Add(aiMessage);

        // 用量信息
        if (response.TryGet("usage", out JsonObject usageObject))
        {
            expressionContext.Parameters.SetOriginal(Parent.Usage.GlobalName, usageObject);
            // 总消耗Token数
            long totalTokens = (long)expressionContext.Parameters.Get(runningContext, Parent.TotalTokens.GlobalName);
            totalTokens += usageObject.GetValue<long>("total_tokens");
            expressionContext.Parameters.SetOriginal(Parent.TotalTokens.GlobalName, totalTokens);
        }

        // 工具调用
        if (aiMessage.ContainsKey("tool_calls"))
        {
            JsonArray toolCallResults = await InvokeToolCalls(runningContext, expressionContext, aiMessage.Get<JsonArray>("tool_calls"));
            expressionContext.Parameters.SetOriginal(Parent.AiOutputToolCalls.GlobalName, toolCallResults);

            // 再插入本轮工具调用结果插入历史消息
            foreach(var toolCallResult in toolCallResults)
            {
                historyMessages.Add(toolCallResult);
            }
        }
    }

    #region 加入工具

    /// <summary>
    /// 加入工具
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="requestObject"></param>
    private void AddTools(IRunningContext runningContext, JsonObject requestObject)
    {
        // 优先处理必选工具
        if (!RequiredTool.IsEmpty)
        {
            JsonArray toolsJson = new JsonArray();
            requestObject.Add("tools", toolsJson);

            AiTool requiredTool = runningContext.Service<IAiToolService>().Get(RequiredTool);
            toolsJson.Add(requiredTool.GetJsonSchema(runningContext));

            requestObject.Add("tool_choice", requiredTool.GetJsonSchema4Choice(runningContext));
            return;
        }

        // 其次处理可选工具
        if (Tools != null && Tools.Length > 0)
        {
            JsonArray toolsJson = new JsonArray();
            requestObject.Add("tools", toolsJson);

            foreach (var toolId in Tools)
            {
                AiTool tool = runningContext.Service<IAiToolService>().Get(toolId);
                toolsJson.Add(tool.GetJsonSchema(runningContext));
            }

            return;
        }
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
    private async Task<JsonObject> Post(IRunningContext runningContext, HttpRequestMessage requestMessage, JsonObject requestObject)
    {
        HttpClient httpClient = runningContext.Kernel.CreateHttpClient();

        // 发起请求
        try
        {
            using HttpResponseMessage response = await httpClient.SendAsync(requestMessage, HttpCompletionOption.ResponseHeadersRead);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new EaException($"HTTP {(int)response.StatusCode} {response.ReasonPhrase}: {responseText}");
            }

            return JsonNode.Parse(responseText).AsObject();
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
    /// <param name="expressionContext"></param>
    /// <param name="toolCallsJson"></param>
    /// <returns></returns>
    private async Task<JsonArray> InvokeToolCalls(IRunningContext runningContext, ExpressionContext expressionContext, JsonArray toolCallsJson)
    {
        JsonArray resultsJson = new JsonArray();
        foreach (JsonObject toolCallJson in toolCallsJson)
        {
            resultsJson.Add(await InvokeToolCall(runningContext, expressionContext, toolCallJson));
        }
        return resultsJson;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="toolCallJson"></param>
    /// <returns></returns>
    private async Task<JsonObject> InvokeToolCall(IRunningContext runningContext, ExpressionContext expressionContext, JsonObject toolCallJson)
    {
        string id = toolCallJson.GetValue<string>("id");
        string type = toolCallJson.GetValue<string>("type");
        string name;
        switch (type)
        {
            case "function":
                name = toolCallJson.Get<JsonObject>("function").GetValue<string>("name");
                break;

            default:
                throw new NotSupportedException($"不支持工具类型{type}");
        }

        AiTool tool = runningContext.Service<IAiToolService>().Get(name);

        JsonObject resultJson = new JsonObject();
        resultJson.AddValue("role", "tool")
            .AddValue("tool_call_id", id);
        resultJson.AddValue("content", await tool.ExecuteAsync(runningContext, toolCallJson));

        // 工具调用后动作集，用于记录工具调用细节
        // 如：获取参考文献的工具调用后，记录本任务/问题引用的参考文献
        if (!AfterToolInvoked.IsEmpty)
        {
            // {"function":{"name","arguments"}}
            ExpressionContext atiec = new ExpressionContext(expressionContext, AfterToolInvokedExpressionResource);
            atiec.Parameters.Set(ToolInvoke.GlobalName, toolCallJson);
            await AfterToolInvoked.ExecuteAsync(runningContext, atiec);
        }

        return resultJson;
    }

    #endregion

    #endregion
}
