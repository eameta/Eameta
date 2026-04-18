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
using Ea.Data.Graphic;
using Ea.Net;
using Ea.Web.Configuration;
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Ea.Web.UI;
using FormatWith;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class UrlBuilder: IUrlBuilder
    {
        private readonly Responder responder;
        private readonly ResponderMold responderMold;
        private readonly NameObjectCollection parameters = new NameObjectCollection();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="responderType"></param>
        public UrlBuilder(Kernel kernel, Type responderType)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(responderType), responderType);

            responderMold = ResponderMold.GetManager(kernel).Get(responderType);
            if(responderMold.IsMultiple)
            {
                throw new ArgumentException(string.Format(Resources.Ex_Ea_Web_UrlBuilder_NotSupportMultipleResponderMold, responderType));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="responderMold"></param>
        public UrlBuilder(ResponderMold responderMold)
        {
            ArgumentValidation.CheckNull(nameof(responderMold), responderMold);
            if (responderMold.IsMultiple)
            {
                throw new ArgumentException(string.Format(Resources.Ex_Ea_Web_UrlBuilder_NotSupportMultipleResponderMold, responderMold.Type));
            }
            this.responderMold = responderMold;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="responder"></param>
        public UrlBuilder( Responder responder)
        {
            ArgumentValidation.CheckNull(nameof(responder), responder);
            this.responder = responder;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public NameObjectCollection Parameters
        {
            get { return parameters; }
        }

        #region 历史页面

        /// <summary>
        /// 加入历史页面（给目标页面设置历史页面，回退时会回到该历史页面）
        /// </summary>
        /// <param name="src"></param>
        /// <param name="title"></param>
        /// <returns></returns>
        public UrlBuilder AddHistory(string src, string title)
        {
            ArgumentValidation.CheckEmpty(nameof(src), src);
            string existed = Parameters[WebUtil.QUERY_PARAM_HISTORIES] as string;
            Parameters[WebUtil.QUERY_PARAM_HISTORIES] = WebUtil.AddHistory(existed, (src, title));
            return this;
        }

        /// <summary>
        /// 继承QueryString中的历史参数（给目标页面设置历史页面，回退时会回到该历史页面）
        /// </summary>
        /// <param name="queryString"></param>
        /// <returns></returns>
        public UrlBuilder SetHistories(RequestNameValueAccessObject queryString)
        {
            ArgumentValidation.CheckNull(nameof(queryString), queryString);
            if (queryString.TryGet(WebUtil.QUERY_PARAM_HISTORIES, out string histories))
            {
                if (!string.IsNullOrEmpty(histories))
                {
                    Parameters.Add(WebUtil.QUERY_PARAM_HISTORIES, histories);
                }
            }
            return this;
        }

        /// <summary>
        /// 清除历史参数
        /// </summary>
        /// <returns></returns>
        public UrlBuilder ClearHistories()
        {
            Parameters.Remove(WebUtil.QUERY_PARAM_HISTORIES);
            return this;
        }

        /// <summary>
        /// 清除历史参数
        /// </summary>
        /// <param name="builder"></param>
        /// <returns></returns>
        public static SimpleUrlBuilder ClearHistories(SimpleUrlBuilder builder)
        {
            ArgumentValidation.CheckNull(nameof(builder), builder);
            return builder.Remove(WebUtil.QUERY_PARAM_HISTORIES);
        }

        #endregion

        /// <summary>
        /// 设置模式窗口标记
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public UrlBuilder SetModalFlag(bool value)
        {
            parameters[Control.SYS_PARAM_MODAL_FLAG] = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public UrlBuilder Add(string name, object value)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            parameters.Add(name, value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        void IUrlBuilder.Add(string name, object value)
        {
            InternalAdd(name, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public UrlBuilder AddIf(bool condition, string name, object value)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            if(condition)
            {
                parameters.Add(name, value);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public UrlBuilder AddIfNotNull(string name, object value)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            if (value != null)
            {
                parameters.Add(name, value);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameValues"></param>
        /// <returns></returns>
        public UrlBuilder BatchAdd(NameObjectCollection nameValues)
        {
            if (nameValues == null)
            {
                return this;
            }

            int count = nameValues.Count;
            for (int i = 0; i < count; i++)
            {
                DictionaryEntry entry = nameValues[i];
                InternalAdd((string)entry.Key, entry.Value);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        internal UrlBuilder InternalAdd(string name, object value)
        {
            parameters.Add(name, value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        private string InternalToString(IRunningContext runningContext, Encoding encoding)
        {
            StringBuilder builder = new StringBuilder();
            HashSet<string> excludes = new HashSet<string>();
            builder.Append(GetPath(runningContext, excludes));
            AppendQueryString(runningContext, builder, encoding, excludes);
            if (builder.Length > 4096)
            {
                throw new WebException($"Url is too long, current length is {builder.Length}.");
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string ToUrl(IRunningContext runningContext)
        {
            return InternalToString(runningContext, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public string ToAbsoluteUrl(IRunningContext runningContext, HttpRequest httpRequest)
        {
            return string.Concat(httpRequest.PathBase, InternalToString(runningContext, null));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pathBase"></param>
        /// <returns></returns>
        public string ToAbsoluteUrl(IRunningContext runningContext, string pathBase)
        {
            return string.Concat(pathBase, InternalToString(runningContext, null));
        }

        #region 获取路径部分

        /// <summary>
        /// 获取路径部分
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="excludes"></param>
        /// <returns></returns>
        private string GetPath(IRunningContext runningContext, HashSet<string> excludes)
        {
            ResponderKey responderKey;
            string path;
            if (responderMold != null)
            {
                if (responderMold.IsSingle)
                {
                    responderKey = responderMold.SingleResponderKey;
                    path = responderMold.Path;
                }
                else
                {
                    throw new WebException("ResponderMold is multiple, need responder.");
                }
            }
            else
            {
                if (responder == null)
                {
                    throw new WebException("Responder is null.");
                }
                else
                {
                    responderKey = responder.Key;
                    path = responder.Path;
                }
            }

            Kernel kernel = runningContext.Kernel;
            UrlRewriting urlRewriting = MetaUtil.GetSingleton<UrlRewriting>(runningContext);
            // Url 重写
            UrlRewritingItem urlRewritingItem;
            if (urlRewriting.Items.TryGet(responderKey, out urlRewritingItem) && !string.IsNullOrEmpty(urlRewritingItem.Pattern))
            {
                foreach(string patternParameter in urlRewritingItem.PatternParameters)
                {
                    excludes.Add(patternParameter);
                }
                return "/" + urlRewritingItem.Pattern.FormatWith((parameter, format) =>
                    {
                        object value = parameters[parameter];
                        return new ReplacementResult(true, value == null ? string.Empty : kernel.Plain.Serialize(value));
                    });
            }
            else
            {
                return "/" + path;
            }
        }

        #endregion

        #region 获取参数部分

        /// <summary>
        /// 获取参数部分
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        /// <param name="encoding"></param>
        /// <param name="excludes"></param>
        private void AppendQueryString(IRunningContext runningContext, StringBuilder builder, Encoding encoding, HashSet<string> excludes)
        {
            Kernel kernel = runningContext.Kernel;

            int count = parameters.Count;
            if(count == 0)
            {
                return;
            }

            bool first = true;
            for(int i = 0; i < count; i++)
            {
                DictionaryEntry entry = parameters[i];
                string name = (string)entry.Key;

                if (excludes.Contains(name))
                {
                    continue;
                }

                if(first)
                {
                    first = false;
                    builder.Append(Formatter.QUESTION_MARK_CHAR);
                }
                else
                {
                    builder.Append(Formatter.AMPERSAND_CHAR);
                }

                object value = entry.Value;
                if (value == null)
                {
                    builder.Append(encoding == null ? HttpUtil.UrlEncode(name) : HttpUtil.UrlEncode(name, encoding));
                }
                else
                {
                    string valueString = kernel.Plain.Serialize(value);
                    if (encoding == null)
                    {
                        builder.Append(HttpUtil.UrlEncode(name)).Append(Formatter.EQUAL_CHAR).Append(HttpUtil.UrlEncode(valueString));
                    }
                    else
                    {
                        builder.Append(HttpUtil.UrlEncode(name, encoding)).Append(Formatter.EQUAL_CHAR).Append(HttpUtil.UrlEncode(valueString, encoding));
                    }
                }
            }
        }

        #endregion

        /// <summary>
        /// 设置参数到链接控件
        /// </summary>
        /// <param name="htmlA"></param>
        public void SetTo(HtmlA htmlA)
        {
            ArgumentValidation.CheckNull(nameof(htmlA), htmlA);
            if (responder != null)
            {
                htmlA.SetResponderKey(responder.Key);
            }
            else
            {
                htmlA.SetResponder(responderMold.Type);
            }

            int count = parameters.Count;
            for (int i = 0; i < count; i++)
            {
                DictionaryEntry entry = parameters[i];
                htmlA.AddParameter((string)entry.Key, entry.Value);
            }
        }

        #region 帮助方法-创建

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static UrlBuilder Create<T>(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return new UrlBuilder(kernel, typeof (T));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responderKey"></param>
        /// <returns></returns>
        public static UrlBuilder Create(IRunningContext runningContext, ResponderKey responderKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return new UrlBuilder(Responder.Get(runningContext, responderKey));
        }

        #endregion
    }
}
