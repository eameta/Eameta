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

namespace Ea.Acting
{
    /// <summary>
    /// 请求动作
    /// </summary>
    [UsualMetaModel]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("efdb7703-ea32-483a-821c-e5c1e144ee24")] //0377dbef32ea3a48821ce5c1e144ee24
    public sealed class RequestAction : Action, IMetaModelEasyExpressionResource
    {
        private ExpressionResource expressionResource;
        internal Dictionary<string, IParameter> responseParameters;

        internal Dictionary<string, DataItemResource> dataItemResources;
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
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            StringBuilder logger = new StringBuilder();

            string evaluatedUrl = new DynamicText(Url).Evaluate(runningContext, expressionContext);

            HttpClientHandler httpClientHandler = new HttpClientHandler();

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
                var memoryStream = new MemoryStream();
                // 流式估值：直接写入 memoryStream，不生成大字符串
                new DynamicText(RequestBody).EvaluateTo(runningContext, expressionContext, requestContentEncoding, memoryStream);
                memoryStream.Position = 0; // 重置位置供读取

                request.Content = new StreamContent(memoryStream);
                request.Content.Headers.ContentType = WebRequestOptions.GetContentType(RequestContentType, requestContentEncoding, null);
            }

            // 请求内容（附件）

            HttpClient httpClient = new(httpClientHandler);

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

                using (HttpResponseMessage response = httpClient.Send(request))
                {
                    new ResponseProcessor()
                    {
                        action = this,
                        response = response,
                        request = request
                    }.Execute(runningContext, expressionContext);
                }
            }
            catch (WebException ex)
            {
                string responseError = null;
                if (ex.Response != null)
                {
                    Stream responseStream = ex.Response.GetResponseStream();
                    if (responseStream != null)
                    {
                        Encoding encoding = HttpRequestUtil.ParseContentTypeEncoding(ex.Response.ContentType) ?? Encoding.UTF8;
                        responseError = new StreamReader(responseStream, encoding).ReadToEnd();
                        responseStream.Close();
                    }
                }

                throw new EaException(responseError, ex);
            }
            finally
            {
                httpClient.Dispose();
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
            public HttpRequestMessage request;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="expressionContext"></param>
            public void Execute(IRunningContext runningContext, ExpressionContext expressionContext)
            {
                Encoding responseEncoding = HttpRequestUtil.ParseContentTypeEncoding(response.Content.Headers.ContentEncoding) ?? Encoding.UTF8;

                byte[] responseBytes;
                using (Stream responseStream = response.Content.ReadAsStream())
                {
                    if (responseStream == null)
                    {
                        // 内容为空，网络错误
                        throw new EaException(string.Format("Request return null, url: {0}.", request.RequestUri));
                    }

                    responseBytes = Util.ReadAllBytes(responseStream);
                    responseStream.Close();
                }

                if (action.ResponseContentType == WebResponseContentType.Binary)
                {
                    // 二进制
                    expressionContext.Parameters.Set(action.binaryDir.GlobalName, responseBytes);
                }
                else
                {
                    // 文本类
                    string responseText = responseEncoding.GetString(responseBytes);
                    expressionContext.Parameters.Set(action.stringDir.GlobalName, responseText);
                    switch (action.ResponseContentType)
                    {
                        case WebResponseContentType.Json:
                            JsonObject jsonObject = JsonObject.Deserialize(responseText);
                            expressionContext.Parameters.Set(action.jsonDir.GlobalName, jsonObject);
                            break;

                        case WebResponseContentType.Xml:
                            XmlDocument xmlDoc = new XmlDocument();
                            xmlDoc.LoadXml(responseText);
                            expressionContext.Parameters.Set(action.xmlDir.GlobalName, xmlDoc.DocumentElement);
                            break;
                    }
                }
            }
        }

        #endregion
    }
}