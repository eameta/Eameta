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
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Net
{
    /// <summary>
    /// 
    /// </summary>
    public static class HttpRequestUtil
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public static string GetString(Kernel kernel, string url)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckEmpty(nameof(url), url);

            WebRequestOptions options = new WebRequestOptions();
            options.Method = WebRequestMethod.GET;
            return RequestStringInternal(kernel, url, Encoding.UTF8, options);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="url"></param>
        /// <param name="postData"></param>
        /// <returns></returns>
        public static string PostString(Kernel kernel, string url, string postData)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckEmpty(nameof(url), url);

            WebRequestOptions options = new WebRequestOptions();
            options.Method = WebRequestMethod.POST;
            if (postData != null)
            {
                options.PostData = Encoding.UTF8.GetBytes(postData);
            }
            return RequestStringInternal(kernel, url, Encoding.UTF8, options);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="url"></param>
        /// <param name="resultEncoding"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static string RequestString(Kernel kernel, string url, Encoding resultEncoding, WebRequestOptions options)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckEmpty(nameof(url), url);
            ArgumentValidation.CheckNull(nameof(resultEncoding), resultEncoding);
            ArgumentValidation.CheckNull(nameof(options), options);
            return RequestStringInternal(kernel, url, resultEncoding, options);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="url"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static byte[] Request(Kernel kernel, string url, WebRequestOptions options)
        {
            ArgumentValidation.CheckEmpty(nameof(url), url);
            ArgumentValidation.CheckNull(nameof(options), options);

            Stream responseStream = RequestInternal(kernel, url, options);
            if (responseStream == null)
            {
                return null;
            }

            byte[] result = Util.ReadAllBytes(responseStream);
            Logger.DebugFormat("Response {0} bytes data on {1} {2}", result.Length, options.Method, url);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="url"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static HttpResponseMessage GetResponse(Kernel kernel, string url, WebRequestOptions options)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckEmpty(nameof(url), url);
            ArgumentValidation.CheckNull(nameof(options), options);
            return GetResponseImpl(kernel, url, options);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="url"></param>
        /// <param name="resultEncoding"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        private static string RequestStringInternal([NotNull] Kernel kernel, string url, Encoding resultEncoding, WebRequestOptions options)
        {
            Debug.AssertIsNotNull(kernel);
            Debug.AssertIsNotEmpty(url);
            Debug.AssertIsNotNull(resultEncoding);
            Debug.AssertIsNotNull(options);

            Stream responseStream = RequestInternal(kernel, url, options);
            if (responseStream == null)
            {
                return null;
            }

            byte[] bytes = Util.ReadAllBytes(responseStream);
            int start = 0;
            if (resultEncoding == Encoding.UTF8)
            {
                // 去掉BOM
                if (bytes.Length > 3 && bytes[0] == 0xef && bytes[1] == 0xbb && bytes[2] == 0xbf)
                {
                    start = 3;
                }
            }
            string result = resultEncoding.GetString(bytes, start, bytes.Length - start);
            Logger.DebugFormat(@"Response {0} length string on {1} {2}
{3}", result.Length, options.Method, url, result);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        private static Stream RequestInternal(Kernel kernel, string url, WebRequestOptions options)
        {
            Stream responseStream = GetResponseImpl(kernel, url, options).Content.ReadAsStream();
            if (responseStream == null)
            {
                Logger.WarnFormat("Response null on {0} {1}", options.Method, url);
            }
            return responseStream;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="url"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        private static HttpResponseMessage GetResponseImpl(Kernel kernel, string url, WebRequestOptions options)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
            Debug.AssertIsNotEmpty(url);
            Debug.AssertIsNotNull(options);
#endif
            HttpClientHandler handler = new HttpClientHandler();
            if (options.Certificate != null)
            {
                handler.ClientCertificateOptions = ClientCertificateOption.Manual;
                handler.SslProtocols = SslProtocols.Tls12;
                handler.ClientCertificates.Add(options.Certificate);
            }

            HttpRequestMessage request = new();
            if (options.PostString != null)
            {
                request.Content = new StringContent(options.PostString, options.Encoding);
            }
            else if (options.PostData!= null)
            {
                request.Content = new ByteArrayContent(options.PostData);
            }
            else
            {
                request.Content = new StringContent(string.Empty);
            }

            HttpClient httpClient = kernel.CreateHttpClient();
            try
            {
                if (options.Timeout > 0)
                {
                    httpClient.Timeout = TimeSpan.FromMilliseconds(options.Timeout);
                }

                if (Logger.IsDebugEnabled)
                {
                    if (options.PostData == null)
                    {
                        Logger.DebugFormat(@"Request 0 bytes data on {0} {1}", options.Method, url);
                    }
                    else
                    {
                        if (options.PostString != null)
                        {
                            Logger.DebugFormat(@"Request {0} length string on {1} {2}
{3}", options.Method, url, options.PostString.Length, options.PostString);
                        }
                        else
                        {
                            Logger.DebugFormat(@"Request {0} bytes data on {0} {1}", options.Method, url, options.PostData.Length);
                        }
                    }
                }

                request.RequestUri = new Uri(url, UriKind.RelativeOrAbsolute);
                request.Method = options.GetMethod();

                request.Content.Headers.ContentLength = 0;
                if (options.PostData != null)
                {
                    request.Content.Headers.ContentType = options.GetContentType();
                    request.Content.Headers.ContentLength = options.PostData.Length;
                }

                if (!string.IsNullOrEmpty(options.Accept))
                {
                    request.Headers.Accept.Add(MediaTypeWithQualityHeaderValue.Parse(options.Accept));
                }
                if (!string.IsNullOrEmpty(options.UserAgent))
                {
                    request.Headers.UserAgent.Add(ProductInfoHeaderValue.Parse(options.UserAgent));
                }

                if (options.Headers.Count > 0)
                {
                    foreach(string name in options.Headers.Keys)
                    {
                        request.Headers.Add(name, options.Headers.GetValues(name));
                    }
                }

                return httpClient.Send(request);
            }
            catch (WebException ex)
            {
                string responseError = null;
                if (ex.Response != null)
                {
                    Stream responseStream = ex.Response.GetResponseStream();
                    if (responseStream != null)
                    {
                        responseError = new StreamReader(responseStream, Encoding.UTF8).ReadToEnd();
                    }
                }

                Logger.Error(String.Format(@"Error on {0} {1}
{2}", request.Method, url, responseError ?? "<Null Response>"), ex);

                throw;
            }
            finally
            {
                httpClient.Dispose();
            }
        }


        /// <summary>
        /// 根据响应头判断编码，无法判断时返回空
        /// </summary>
        /// <param name="contentType"></param>
        /// <returns></returns>
        public static Encoding ParseContentTypeEncoding(string contentType)
        {
            if (contentType == null)
            {
                return null;
            }

            string charset = Util.StringMatch(contentType, @"charset=(?<a>[a-zA-Z0-9\-]+)($|\s|;)", 0, "a");
            if (String.IsNullOrEmpty(charset))
            {
                return null;
            }

            try
            {
                return Encoding.GetEncoding(charset);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 根据响应头判断编码，无法判断时返回空
        /// </summary>
        /// <param name="contentEncodings"></param>
        /// <returns></returns>
        public static Encoding ParseContentTypeEncoding(ICollection<string> contentEncodings)
        {
            if (contentEncodings == null || contentEncodings.Count == 0)
            {
                return null;
            }

            foreach(string encoding in contentEncodings)
            {
                try
                {
                    return Encoding.GetEncoding(encoding);
                }
                catch
                {
                    // 忽略错误
                }
            }

            return null;
        }
    }
}
