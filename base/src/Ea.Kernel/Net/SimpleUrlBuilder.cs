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
using System.Collections;
using System.Collections.Specialized;
using System.Text;
using Ea.Data;
using Ea.Properties;

namespace Ea.Net
{
    /// <summary>
    /// 简单Url生成器
    /// </summary>
    public sealed class SimpleUrlBuilder : ICloneable, IUrlBuilder
    {
        private readonly string path;
        private readonly NameObjectCollection parameters = new NameObjectCollection();

        /// <summary>
        /// 简单Url生成器
        /// </summary>
        public SimpleUrlBuilder()
        {
        }

        /// <summary>
        /// 简单Url生成器
        /// </summary>
        /// <param name="url"></param>
        public SimpleUrlBuilder(string url)
        {
            ArgumentValidation.CheckEmpty(nameof(url), url);

            int pathPosition = url.IndexOf('?');
            if (pathPosition == -1)
            {
                path = url;
                return;
            }

            path = url.Substring(0, pathPosition);
            string queryString = url.Substring(pathPosition + 1);
            AddQueryString(queryString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="parameters"></param>
        private SimpleUrlBuilder(string path, NameObjectCollection parameters)
        {
            this.path = path;
            foreach (string name in parameters.AllKeys)
            {
                object value = parameters[name];
                this.parameters.Add(name, value);
            }
        }

        /// <summary>
        /// 路径
        /// </summary>
        public string Path
        {
            get { return path; }
        }

        /// <summary>
        /// 增加参数
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public SimpleUrlBuilder Add(string name, object value)
        {
            InnerAdd(name, value, false);
            return this;
        }

        /// <summary>
        /// 增加参数
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="overlay">覆盖已有参数</param>
        /// <returns></returns>
        public SimpleUrlBuilder Add(string name, object value, bool overlay)
        {
            InnerAdd(name, value, overlay);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameValues"></param>
        /// <returns></returns>
        public SimpleUrlBuilder BatchAdd(NameValueCollection nameValues)
        {
            ArgumentValidation.CheckNull(nameof(nameValues), nameValues);
            foreach (string name in nameValues.AllKeys)
            {
                string[] values = nameValues.GetValues(name);
                if (values == null)
                {
                    continue;
                }

                foreach (string value in values)
                {
                    InnerAdd(name, value, false);
                }
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameValues"></param>
        /// <returns></returns>
        public SimpleUrlBuilder BatchAdd(NameObjectCollection nameValues)
        {
            if (nameValues == null)
            {
                return this;
            }

            int count = nameValues.Count;
            for (int i = 0; i < count; i++)
            {
                DictionaryEntry entry = nameValues[i];
                InnerAdd((string) entry.Key, entry.Value, false);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        void IUrlBuilder.Add(string name, object value)
        {
            InnerAdd(name, value, false);
        }

        /// <summary>
        /// 根据条件增加参数（当条件为真时增加）
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public SimpleUrlBuilder AddIf(bool condition, string name, object value)
        {
            if (condition)
            {
                InnerAdd(name, value, false);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="overlay"></param>
        private void InnerAdd(string name, object value, bool overlay)
        {
            if (overlay)
            {
                parameters.Remove(name);
            }
            parameters.Add(name, value);
        }

        /// <summary>
        /// 删除参数
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public SimpleUrlBuilder Remove(string name)
        {
            parameters.Remove(name);
            return this;
        }

        /// <summary>
        /// 获取指定名称参数值
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public T Get<T>(Kernel kernel, string name)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(name), name);

            object value = parameters[name];
            if (value == null)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Net_SimpleUrlBuilder_NotFoundByName, name));
            }

            if (value.GetType() == typeof (T))
            {
                return (T) value;
            }

            string valueString = value as string;
            if (valueString != null)
            {
                return kernel.Plain.Deserialize<T>(valueString);
            }

            return kernel.Plain.Deserialize<T>(kernel.Plain.Serialize(value));
        }

        /// <summary>
        /// 获取指定名称参数值，找不到时返回空值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <param name="name"></param>
        /// <param name="_default"></param>
        /// <returns></returns>
        public T Get<T>(Kernel kernel, string name, T _default)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(name), name);

            object value = parameters[name];
            if (value == null)
            {
                return _default;
            }

            if (value is T)
            {
                return (T) value;
            }

            string valueString = value as string;
            if (valueString != null)
            {
                return kernel.Plain.Deserialize<T>(valueString);
            }

            return kernel.Plain.Deserialize<T>(kernel.Plain.Serialize(value));
        }

        /// <summary>
        /// 加入一段QueryString
        /// </summary>
        /// <param name="queryString"></param>
        /// <returns></returns>
        public SimpleUrlBuilder AddQueryString(string queryString)
        {
            if (String.IsNullOrEmpty(queryString))
            {
                return this;
            }

            string qs = queryString.TrimStart('?');
            string[] nameValues = qs.Split('&');

            foreach (string nameValue in nameValues)
            {
                string[] nv = nameValue.Split('=');
                if (nv.Length == 1)
                {
                    InnerAdd(HttpUtil.UrlDecode(nv[0]), String.Empty, false);
                }
                else if (nv.Length == 2)
                {
                    InnerAdd(HttpUtil.UrlDecode(nv[0]), HttpUtil.UrlDecode(nv[1]), false);
                }
                else
                {
                    throw new ArgumentOutOfRangeException("queryString", nameValue, String.Empty);
                }
            }

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="builder"></param>
        /// <param name="questionMark"></param>
        /// <param name="encoding"></param>
        private void AppendQuery(Kernel kernel, StringBuilder builder, bool questionMark, Encoding encoding)
        {
            int parameterCount = parameters.Count;

            if (parameterCount == 0)
            {
                return;
            }

            bool first = true;
            for (int i = 0; i < parameterCount; i++)
            {
                DictionaryEntry parameter = parameters[i];

                string name = (string) parameter.Key;

                if (first)
                {
                    first = false;
                    if (questionMark)
                    {
                        builder.Append('?');
                    }
                }
                else
                {
                    builder.Append('&');
                }

                object value = parameter.Value;
                string valueString = kernel.Plain.Serialize(value);
                if (valueString == null)
                {
                    builder.AppendFormat(encoding == null ? HttpUtil.UrlEncode(name) : HttpUtil.UrlEncode(name, encoding));
                }
                else
                {
                    if (encoding == null)
                    {
                        builder.AppendFormat("{0}={1}", HttpUtil.UrlEncode(name), HttpUtil.UrlEncode(valueString));
                    }
                    else
                    {
                        builder.AppendFormat("{0}={1}", HttpUtil.UrlEncode(name, encoding), HttpUtil.UrlEncode(valueString, encoding));
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        private string InnerToUrl(Kernel kernel, Encoding encoding)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(Path);
            AppendQuery(kernel, builder, true, encoding);
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public string ToUrl(Kernel kernel, Encoding encoding)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(encoding), encoding);
            return InnerToUrl(kernel, encoding);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public string ToUrl(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return InnerToUrl(kernel, Encoding.UTF8);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string ToUrl(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return InnerToUrl(runningContext.Kernel, Encoding.UTF8);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pathBase"></param>
        /// <returns></returns>
        public string ToAbsoluteUrl(IRunningContext runningContext, string pathBase)
        {
            if (string.IsNullOrEmpty(pathBase))
            {
                return InnerToUrl(runningContext.Kernel, Encoding.UTF8);
            }

            string url = InnerToUrl(runningContext.Kernel, Encoding.UTF8);
            if (url.StartsWith("/"))
            {
                return string.Concat(pathBase, url);
            }
            return url;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SimpleUrlBuilder Clone()
        {
            return new SimpleUrlBuilder(path, parameters);
        }

        #region ICloneable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        object ICloneable.Clone()
        {
            return Clone();
        }

        #endregion
    }
}