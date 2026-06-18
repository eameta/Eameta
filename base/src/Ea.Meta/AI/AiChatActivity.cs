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
using Ea.Net;
using Ea.Text;
using Ea.Xml;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static QRCoder.PayloadGenerator.ShadowSocksConfig;

namespace Ea.AI;

/// <summary>
/// AI对话补全步骤
/// </summary>
[XmlSerializable]
[GuidAttribute("5a73a003-ea67-4f5c-b090-f4f08fee0bd3")] //03a0735a67ea5c4fb090f4f08fee0bd3
public sealed class AiChatActivity: AiActivity
{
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
    /// 启用历史会话
    /// </summary>
    public Expression EnableHistoryChat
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
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    protected override async Task InvokeApiAsync(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        string userInput = UserInput.Build(runningContext, expressionContext);
        if (string.IsNullOrEmpty(userInput))
        {
            throw new ArgumentNullException(nameof(UserInput));
        }

        AiAccount account = Parent.AccountGroup.GetAccount(runningContext);

        JsonDictionary requestObject = new JsonDictionary()
            .Add("model", account.Model)
            .Add("temperature", Temperature)
            .Add("top_p", TopP);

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

        // 对话消息列表
        JsonArray messages = new JsonArray();

        // 系统提示词
        string systemInput = SystemInput.Build(runningContext, expressionContext);
        if (!string.IsNullOrEmpty(systemInput))
        {
            messages.Add(new JsonDictionary().Add("role", "system").Add("content", systemInput));
        }

        // 历史对话
        if (!Expression.IsNullOrEmpty(EnableHistoryChat) && EnableHistoryChat.Evaluate<bool>(runningContext, expressionContext))
        {
            // 从获取历史对话服务中获取历史对话
        }

        // 人类输入
        messages.Add(new JsonDictionary().Add("role", "user").Add("content", userInput));

        // 请求
        HttpRequestMessage request = new HttpRequestMessage();
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", account.ApiKey);

        request.Method = HttpMethod.Post;
        request.RequestUri = new Uri(account.Url, UriKind.RelativeOrAbsolute);
        request.Content = new StringContent(requestObject.ToString(), Encoding.UTF8, "application/json");

        JsonDictionary response = await Post(runningContext, request);

        // 分析结果
        JsonArray choices = response.Get<JsonArray>("choices");
        expressionContext.Parameters.Set(Parent.AiChoices.GlobalName, choices);
        // 默认取第一个
        JsonDictionary firstChoice = choices[0].As<JsonDictionary>();
        expressionContext.Parameters.Set(Parent.AiFirstChoice.GlobalName, firstChoice);
        expressionContext.Parameters.Set(Parent.AiOutput.GlobalName, firstChoice.Get<JsonDictionary>("message").GetValue<string>("content"));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="requestMessage"></param>
    /// <returns></returns>
    private async Task<JsonDictionary> Post(IRunningContext runningContext, HttpRequestMessage requestMessage)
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
                throw new EaException($"HTTP {(int)response.StatusCode} {response.ReasonPhrase}: {responseText}");
            }

            return JsonObject.Deserialize(responseText).As<JsonDictionary>();
        }
        catch (HttpRequestException ex)
        {
            throw new EaException($"HTTP {(int?)ex.StatusCode}: {ex.Message}", ex);
        }
    }
}
