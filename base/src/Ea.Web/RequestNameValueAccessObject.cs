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
using System.Diagnostics;
using System.Text;
using Ea.Web.Properties;
using Microsoft.AspNetCore.Http;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public class RequestNameValueAccessObject
    {
        private readonly Kernel kernel;
        private readonly IFormCollection forms;
        private readonly IQueryCollection queries;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="forms"></param>
        internal RequestNameValueAccessObject(Kernel kernel, IFormCollection forms)
        {
            Debug.Assert(kernel != null);
            Debug.Assert(forms != null);
            this.kernel = kernel;
            this.forms = forms;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="queries"></param>
        internal RequestNameValueAccessObject(Kernel kernel, IQueryCollection queries)
        {
            Debug.Assert(kernel != null);
            this.kernel = kernel;
            this.queries = queries;
        }

        /// <summary>
        /// 
        /// </summary>
        protected RequestNameValueAccessObject()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        protected virtual string InnerGet(string name)
        {
            if (queries != null)
            {
                return queries[name];
            }
            else
            {
                return forms[name];
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        protected virtual string[] InnerGets(string name)
        {
            if (queries != null)
            {
                return queries[name].ToArray();
            }
            else
            {
                return forms[name].ToArray();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual ICollection<String> InnerGetKeys()
        {
            if (queries != null)
            {
                return queries.Keys;
            }
            else
            {
                return forms.Keys;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public T Get<T>(string name)
        {
            return kernel.Plain.Deserialize<T>(EnsureGetString(name));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="_default"></param>
        /// <returns></returns>
        public T Get<T>(string name, T _default)
        {
            string valueString = InnerGet(name);
            if (string.IsNullOrEmpty(valueString))
            {
                return _default;
            }
            return kernel.Plain.Deserialize<T>(valueString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="_default"></param>
        /// <returns></returns>
        public T SafeGet<T>(string name, T _default)
        {
            try
            {
                string valueString = InnerGet(name);
                if (string.IsNullOrEmpty(valueString))
                {
                    return _default;
                }
                return kernel.Plain.Deserialize<T>(valueString);
            }
            catch
            {
                return _default;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public T[] GetArray<T>(string name)
        {
            string[] valueStrings = GetValues(name);
            if (valueStrings == null || valueStrings.Length == 0 || (valueStrings.Length == 1 && string.IsNullOrEmpty(valueStrings[0])))
            {
                return new T[0];
            }

            T[] results = new T[valueStrings.Length];
            for(int i = 0; i < results.Length; i++)
            {
                results[i] = kernel.Plain.Deserialize<T>(valueStrings[i]);
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGet<T>(string name, out T value)
        {
            string valueString = InnerGet(name);
            if(valueString == null)
            {
                value = default(T);
                return false;
            }

            value = kernel.Plain.Deserialize<T>(valueString);
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public string GetString(string name)
        {
            return EnsureGetString(name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public string[] GetValues(string name)
        {
            return InnerGets(name);
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<string> AllKeys
        {
            get
            {
                return InnerGetKeys();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private string EnsureGetString(string name)
        {
            string value = InnerGet(name);
            if (value == null)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Web_RequestNameValueAccessObject_NotFound, name));
            }
            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetString(string name, out string value)
        {
            value = InnerGet(name);
            return value != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public string NullableGetString(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return InnerGet(name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Contains(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return InnerGet(name) != null;
        }

        /// <summary>
        /// 
        /// </summary>
        public static readonly RequestNameValueAccessObject Empty = new RequestNameValueEmptyAccessObject();

        #region 空

        /// <summary>
        /// 
        /// </summary>
        private class RequestNameValueEmptyAccessObject: RequestNameValueAccessObject
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="name"></param>
            /// <returns></returns>
            protected override string InnerGet(string name)
            {
                return null;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="name"></param>
            /// <returns></returns>
            protected override string[] InnerGets(string name)
            {
                return CUtil.EmptyStrings;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override ICollection<string> InnerGetKeys()
            {
                return CUtil.EmptyStrings;
            }
        }

        #endregion
    }
}
