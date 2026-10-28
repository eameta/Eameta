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
using System.Collections.Specialized;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Ea.Net
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class WebRequestOptions
    {
        private byte[] postData;
        private string postString;
        private string boundary;
        private NameValueCollection headers = new NameValueCollection();

        /// <summary>
        /// 
        /// </summary>
        public WebRequestOptions()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public WebRequestMethod Method
        {
            get;
            set;
        } = WebRequestMethod.GET;

        /// <summary>
        /// 特殊指定方法
        /// </summary>
        public string SpecialMethod
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetMethod2()
        {
            return GetMethod2(Method, SpecialMethod);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="method"></param>
        /// <param name="specialMethod"></param>
        /// <returns></returns>
        [Obsolete]
        public static string GetMethod2(WebRequestMethod method, string specialMethod)
        {
            if (!String.IsNullOrWhiteSpace(specialMethod))
            {
                return specialMethod;
            }

            switch (method)
            {
                case WebRequestMethod.GET:
                    return "GET";

                case WebRequestMethod.POST:
                    return "POST";
            }

            return "GET";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public HttpMethod GetMethod()
        {
            return GetMethod(Method, SpecialMethod);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="method"></param>
        /// <param name="specialMethod"></param>
        /// <returns></returns>
        public static HttpMethod GetMethod(WebRequestMethod method, string specialMethod)
        {
            if (!String.IsNullOrWhiteSpace(specialMethod))
            {
                switch (specialMethod.ToLower())
                {
                    case "get":
                        return HttpMethod.Get;
                    case "post":
                        return HttpMethod.Post;
                    case "put":
                        return HttpMethod.Put;
                    case "options":
                        return HttpMethod.Options;
                    case "delete":
                        return HttpMethod.Delete;
                    case "patch":
                        return HttpMethod.Patch;
                    case "head":
                        return HttpMethod.Head;
                    case "trace":
                        return HttpMethod.Trace;

                    default:
                        return new HttpMethod(specialMethod);
                }
            }

            switch (method)
            {
                case WebRequestMethod.GET:
                    return HttpMethod.Get;

                case WebRequestMethod.POST:
                    return HttpMethod.Post;

                    case WebRequestMethod.PUT:
                    return HttpMethod.Put;

                case WebRequestMethod.HEAD:
                    return HttpMethod.Head;

                case WebRequestMethod.DELETE:
                    return HttpMethod.Delete;
            }

            return HttpMethod.Get;
        }

        /// <summary>
        /// 内容类型
        /// </summary>
        public WebRequestContentType ContentType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public MediaTypeHeaderValue GetContentType()
        {
            return GetContentType(ContentType, Encoding, Boundary);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="encoding"></param>
        /// <param name="boundary"></param>
        /// <returns></returns>
        public static MediaTypeHeaderValue GetContentType(WebRequestContentType contentType, Encoding encoding, string boundary)
        {
            switch (contentType)
            {
                case WebRequestContentType.FormUrlEncode:
                    return new MediaTypeHeaderValue("application/x-www-form-urlencoded") { CharSet = BuildEncoding(encoding) };

                case WebRequestContentType.MultipartFormData:
                    return new MediaTypeHeaderValue(String.Format("multipart/form-data;boundary={0}", boundary)) { CharSet = BuildEncoding(encoding) };

                case WebRequestContentType.Json:
                    return new MediaTypeHeaderValue("application/json") { CharSet = BuildEncoding(encoding) };

                case WebRequestContentType.JsonWithoutEncoding:
                    return new MediaTypeHeaderValue("application/json");

                case WebRequestContentType.Xml:
                    return new MediaTypeHeaderValue("text/xml") { CharSet = BuildEncoding(encoding) };

                default:
                    return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="encoding"></param>
        /// <returns></returns>
        private static string BuildEncoding(Encoding encoding)
        {
            return encoding == null ? String.Empty : encoding.BodyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public byte[] PostData
        {
            get { return postData; }
            set
            {
                if (postString != null)
                {
                    throw new NotSupportedException("Post string is not null, can't set post data.");
                }
                postData = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string PostString
        {
            get { return postString; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Boundary
        {
            get { return boundary ??= Plain.Serialize(Comb.NewComb()); }
            set { boundary = value; }
        }

        /// <summary>
        /// 安全证书
        /// </summary>
        public X509Certificate Certificate
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Encoding Encoding
        {
            get;
            set;
        } = Encoding.UTF8;

        /// <summary>
        /// 设置GetResponse或GetResponseStream的超时值（毫秒为单位）
        /// </summary>
        public int Timeout
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="_encoding"></param>
        public void SetPostString(string value, Encoding _encoding)
        {
            ArgumentValidation.CheckNull("_encoding", _encoding);
            postString = value;
            if (value == null)
            {
                postData = null;
            }
            else
            {
                postData = _encoding.GetBytes(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Accept
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string UserAgent
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public NameValueCollection Headers
        {
            get => headers;
        }
    }
}
