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

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mime;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Ea.Data;
using Ea.Json;
using Ea.Expressive;
using Ea.Net;
using Ea.Text;
using Ea.Xml;
using Ea.Globalization;
using System.Net.Http;

namespace Ea.Acting;

/// <summary>
/// 请求动作
/// </summary>
[UsualMetaModel]
[MetaModelRequires(typeof(Bentity))]
[XmlSerializable]
[GuidAttribute("efdb7703-ea32-483a-821c-e5c1e144ee24")] //0377dbef32ea3a48821ce5c1e144ee24
public sealed class RequestAction : AsyncAction, IMetaModelEasyExpressionResource
{
    /// <summary>
    /// 85KB，绝对安全区（考虑 UTF-16 编码翻倍，保守设为 42KB）
    /// </summary>
    private const long SOH_LIMIT = 42 * 1024;

    private ExpressionResource expressionResource;
    internal Dictionary<string, IParameter> responseParameters;

    internal Dictionary<string, DataItemResource> dataItemResources;
    private DataItemResource isLohDir;
    private DataItemResource binaryDir;
    private DataItemResource stringDir;
    private DataItemResource jsonDir;
    private DataItemResource xmlDir;

    /// <summary>
    /// 请求地址
    /// </summary>
    public string Url
    {
        get;
        set;
    }

    /// <summary>
    /// 请求方法
    /// </summary>
    public WebRequestMethod Method
    {
        get;
        set;
    }

    /// <summary>
    /// 特殊请求方法
    /// </summary>
    public string SpecialMethod
    {
        get;
        set;
    }

    /// <summary>
    /// 超时时长（秒）
    /// </summary>
    public Expression RequestTimeout
    {
        get;
        set;
    }

    /// <summary>
    /// 请求头
    /// </summary>
    public string Headers
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public bool ExpectContinue
    {
        get;
        set;
    }

    /// <summary>
    /// 请求内容类型
    /// </summary>
    public WebRequestContentType RequestContentType
    {
        get;
        set;
    }

    /// <summary>
    /// 请求内容编码
    /// </summary>
    public string RequestContentEncoding
    {
        get;
        set;
    }

    /// <summary>
    /// 请求内容体
    /// </summary>
    public string RequestBody
    {
        get;
        set;
    }

    /// <summary>
    /// 响应内容类型
    /// </summary>
    public WebResponseContentType ResponseContentType
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public override ExpressionResource ExpressionResource => expressionResource;

    #region 初始化

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void InitializeSelf(IRunningContext runningContext)
    {
        base.InitializeSelf(runningContext);

        expressionResource = new ExpressionResource(Parent.ExpressionResource);
        expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext));

        dataItemResources = new Dictionary<string, DataItemResource>();

        // 是否大对象堆（Large Object Heap），大对象堆不容易理解，换成易于理解的“是否文件”
        Add(isLohDir = DataItemResource.Create<bool>(false, Id, "IsFile", "IsFile")
            .AddDisplayName(new PlainMultilingualText("是否文件")));

        if (ResponseContentType == WebResponseContentType.Binary)
        {
            // 二进制
            Add(binaryDir = DataItemResource.Create<byte[]>(false, Id, "Response", "Response")
                .AddDisplayName(new PlainMultilingualText("请求响应二进制")));
        }
        else
        {
            // 文本类
            Add(stringDir = DataItemResource.Create<string>(false, Id, "Response", "Response")
                .AddDisplayName(new PlainMultilingualText("请求响应文本")));
            switch (ResponseContentType)
            {
                case WebResponseContentType.Json:
                    Add(jsonDir = DataItemResource.Create<JsonObject>(false, Id, "ResponseJson", "ResponseJson")
                        .AddDisplayName(new PlainMultilingualText("请求响应Json")));
                    break;

                case WebResponseContentType.Xml:
                    Add(xmlDir = DataItemResource.Create<XmlNode>(false, Id, "ResponseXml", "ResponseXml")
                        .AddDisplayName(new PlainMultilingualText("请求响应Xml")));
                    break;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dataItemResource"></param>
    private void Add(DataItemResource dataItemResource)
    {
        dataItemResources.Add(dataItemResource.GlobalName, dataItemResource);
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    protected override async Task ExecuteAsyncImpl(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        StringBuilder logger = new StringBuilder();

        string evaluatedUrl = new DynamicText(Url).Evaluate(runningContext, expressionContext);

        HttpRequestMessage request = new HttpRequestMessage();
        request.Method = WebRequestOptions.GetMethod(Method, SpecialMethod);
        request.RequestUri = new Uri(evaluatedUrl, UriKind.RelativeOrAbsolute);
        request.Headers.ExpectContinue = ExpectContinue;

        logger.AppendLine(request.Method.ToString());
        logger.AppendLine(evaluatedUrl);

        Encoding requestContentEncoding = String.IsNullOrEmpty(RequestContentEncoding) ? Encoding.UTF8 : Encoding.GetEncoding(RequestContentEncoding);

        // 处理请求头
        if (!String.IsNullOrEmpty(Headers))
        {
            string evaluatedHeaders = new DynamicText(Headers).Evaluate(runningContext, expressionContext);
            foreach (string header in evaluatedHeaders.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
            {
                int colonIndex = header.IndexOf(':');
                if (colonIndex > 0)
                {
                    string name = header.Substring(0, colonIndex).Trim();
                    string value = header.Substring(colonIndex + 1).Trim();
                    request.Headers.TryAddWithoutValidation(name, value);

                    logger.Append(name).Append(": ").AppendLine(value);
                }
            }
        }

        // 请求内容（文本）
        if (!String.IsNullOrEmpty(RequestBody))
        {
            using var memoryStream = new MemoryStream();
            // 流式估值：直接写入 memoryStream，不生成大字符串
            new DynamicText(RequestBody).EvaluateTo(runningContext, expressionContext, requestContentEncoding, memoryStream);
            memoryStream.Position = 0; // 重置位置供读取

            request.Content = new StreamContent(memoryStream);
            request.Content.Headers.ContentType = WebRequestOptions.GetContentType(RequestContentType, requestContentEncoding, null);
        }

        // 请求内容（附件）

        HttpClient httpClient = runningContext.Kernel.CreateHttpClient();

        // 处理
        try
        {
            if (!Expression.IsNullOrEmpty(RequestTimeout))
            {
                int requstTimeout = RequestTimeout.Evaluate<int>(runningContext, expressionContext);
                if (requstTimeout > 0)
                {
                    httpClient.Timeout = TimeSpan.FromSeconds(requstTimeout);
                }
            }

            using HttpResponseMessage response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);

            long? contentLength = response.Content.Headers.ContentLength;
            // 超过SOH时，一律走流式
            bool useStreaming = !contentLength.HasValue || contentLength.Value > SOH_LIMIT;
            object responseObject;

            if (useStreaming)
            {
                // 流式处理
                responseObject = await response.Content.ReadAsStreamAsync();
            }
            else
            {
                // 直接读取到内存，适用于小内容，避免流处理的复杂性
                if (ResponseContentType == WebResponseContentType.Binary)
                {
                    responseObject = await response.Content.ReadAsByteArrayAsync();
                }
                else
                {
                    responseObject = await response.Content.ReadAsStringAsync();
                }
            }

            if (!response.IsSuccessStatusCode)
            {
                // 请求失败，抛出异常
                throw new EaException($"HTTP {(int)response.StatusCode} {response.ReasonPhrase}: {responseObject}");
            }

            await new ResponseProcessor()
            {
                action = this,
                response = response,
                responseObject = responseObject,
                request = request
            }.ExecuteAsync(runningContext, expressionContext);
        }
        catch (HttpRequestException ex)
        {
            throw new EaException($"HTTP {(int?)ex.StatusCode}: {ex.Message}", ex);
        }
    }

    #region IMetaModelEasyExpressionResource

    /// <summary>
    /// 
    /// </summary>
    /// <param name="aliasOrGlobalName"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    bool IMetaModelEasyExpressionResource.TryGetDataItemResource(string aliasOrGlobalName, out DataItemResource value)
    {
        return dataItemResources.TryGetValue(aliasOrGlobalName, out value);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator<DataItemResource> IMetaModelEasyExpressionResource.GetDataItemResourceEnumerator()
    {
        return dataItemResources.Values.GetEnumerator();
    }

    #endregion

    #region 内嵌类 - 响应处理

    /// <summary>
    /// 响应处理
    /// </summary>
    private sealed class ResponseProcessor
    {
        public RequestAction action;
        public HttpResponseMessage response;
        public object responseObject;
        public HttpRequestMessage request;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public async Task ExecuteAsync(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (action.ResponseContentType == WebResponseContentType.Binary)
            {
                await HandleBinaryAsync(runningContext, expressionContext);
            }
            else
            {
                await HandleTextAsync(runningContext, expressionContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private async Task HandleBinaryAsync(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            // responseObject 可能是 byte[]（小文件）或 Stream（大文件）
            if (responseObject is byte[] bytes)
            {
                // 小文件：直接从内存获取
                expressionContext.Parameters.Set(action.isLohDir.GlobalName, false);
                expressionContext.Parameters.Set(action.binaryDir.GlobalName, bytes);
            }
            else if (responseObject is Stream responseStream)
            {
                // 大文件：流式写入临时文件
                string tempFilePath = runningContext.Kernel.TempDir.GetFilePath();
                using (responseStream)
                using (var fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true))
                {
                    await responseStream.CopyToAsync(fileStream);
                }
                expressionContext.Parameters.Set(action.isLohDir.GlobalName, true);
                expressionContext.Parameters.Set(action.binaryDir.GlobalName, tempFilePath);
            }
            else
            {
                throw new EaException($"Unexpected response object type: {responseObject?.GetType().Name ?? "null"}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private async Task HandleTextAsync(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            // responseObject 可能是 string（小文本）或 Stream（大文本）
            string tempFilePath = null;

            if (responseObject is string responseString)
            {
                // 小文本：直接使用
                expressionContext.Parameters.Set(action.isLohDir.GlobalName, false);
                expressionContext.Parameters.Set(action.stringDir.GlobalName, responseString);

                switch (action.ResponseContentType)
                {
                    case WebResponseContentType.Json:
                        JsonObject jsonObject = JsonObject.Deserialize(responseString);
                        expressionContext.Parameters.Set(action.jsonDir.GlobalName, jsonObject);
                        break;

                    case WebResponseContentType.Xml:
                        XmlDocument xmlDoc = new XmlDocument();
                        xmlDoc.LoadXml(responseString);
                        expressionContext.Parameters.Set(action.xmlDir.GlobalName, xmlDoc.DocumentElement);
                        break;
                }
            }
            else if (responseObject is Stream responseStream)
            {
                // 大文本：从流读取
                tempFilePath = runningContext.Kernel.TempDir.GetFilePath();
                using (responseStream)
                using (var fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true))
                {
                    await responseStream.CopyToAsync(fileStream);
                }

                // 
                expressionContext.Parameters.Set(action.isLohDir.GlobalName, true);
                expressionContext.Parameters.Set(action.stringDir.GlobalName, tempFilePath);

                switch (action.ResponseContentType)
                {
                    case WebResponseContentType.Json:
                        JsonObject jsonObject;
                        using (var fileStream = new FileStream(tempFilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true))
                        {
                            jsonObject = JsonObject.Deserialize(fileStream);
                        }
                        expressionContext.Parameters.Set(action.jsonDir.GlobalName, jsonObject);
                        break;

                    case WebResponseContentType.Xml:
                        XmlDocument xmlDoc = new XmlDocument();
                        using (var fileStream = new FileStream(tempFilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true))
                        {
                            xmlDoc.Load(fileStream);
                        }
                        expressionContext.Parameters.Set(action.xmlDir.GlobalName, xmlDoc.DocumentElement);
                        break;
                }
            }
            else
            {
                throw new EaException($"Unexpected response object type: {responseObject?.GetType().Name ?? "null"}");
            }
        }
    }

    #endregion
}