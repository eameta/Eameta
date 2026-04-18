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
using Ea.Extensive;
using Ea.Web.Properties;

namespace Ea.Web.Resource
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class WebResourceManager
    {
        private const string MINIMUN_JS_RESOURCE_NAME = "Ea.Web.Resources.Ea.minimum.js";

        private readonly Dictionary<string, WebResource> keyDictionary = new Dictionary<string, WebResource>();
        private readonly Dictionary<string, WebResource> nameDictionary = new Dictionary<string, WebResource>();
        private readonly WebResource minimumJavascript;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private WebResourceManager(Kernel kernel)
        {
            foreach (Addin addin in kernel.Addin.GetAddins(AddinTypes.Web))
            {
                foreach(WebResourceAttribute attribute in addin.Assembly.GetCustomAttributes(typeof(WebResourceAttribute), false))
                {
                    WebResource webResource = new WebResource(kernel, addin.Assembly, attribute.ResourceName, attribute.ContentType, attribute.ReaderType, attribute.IsVirtual);
                    keyDictionary.Add(webResource.Key, webResource);
                    if (!nameDictionary.ContainsKey(webResource.ResourceName))
                    {
                        nameDictionary.Add(webResource.ResourceName, webResource);
                    }
                }

                // 加载没有直接声明的其它资源，目前有脚本资源
                foreach (string resourceName in addin.Assembly.GetManifestResourceNames())
                {
                    if (!resourceName.EndsWith(".js", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    WebResource webResource = new WebResource(kernel, addin.Assembly, resourceName, "text/javascript", null, false);

                    if (keyDictionary.ContainsKey(webResource.Key))
                    {
                        continue;
                    }

                    keyDictionary.Add(webResource.Key, webResource);
                    if (!nameDictionary.ContainsKey(webResource.ResourceName))
                    {
                        nameDictionary.Add(webResource.ResourceName, webResource);
                    }

                    // 最低要求的脚本，用于页面执行后的回退、关闭对话框等
                    if (resourceName == MINIMUN_JS_RESOURCE_NAME)
                    {
                        minimumJavascript = webResource;
                    }
                }
            }

            // 勾连压缩资源
            foreach (WebResource webResource in nameDictionary.Values)
            {
                if (!webResource.ResourceName.Contains(".min."))
                {
                    continue;
                }

                string uncompressedName = webResource.ResourceName.Replace(".min", string.Empty);
                WebResource uncompressed;
                if (nameDictionary.TryGetValue(uncompressedName, out uncompressed))
                {
                    uncompressed.Compressed = webResource;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public WebResource Get(string key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            try
            {
                return keyDictionary[key];
            }
            catch(KeyNotFoundException ex)
            {
                throw new WebResourceException(String.Format(Resources.Ex_Ea_Web_Resource_WebResourceManager_NotFoundByKey, key), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        internal bool TryGetByName(string resourceName, out WebResource webResource)
        {
#if DEBUG
            Debug.AssertIsNotNull(resourceName);
#endif
            return nameDictionary.TryGetValue(resourceName, out webResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        /// <returns></returns>
        internal WebResource GetByName(string resourceName)
        {
#if DEBUG
            Debug.AssertIsNotNull(resourceName);
#endif
            try
            {
                return nameDictionary[resourceName];
            }
            catch(KeyNotFoundException ex)
            {
                throw new WebResourceException(resourceName, ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        internal bool InternalTryGet(string key, out WebResource webResource)
        {
#if DEBUG
            Debug.AssertIsNotNull(key);
#endif
            return keyDictionary.TryGetValue(key, out webResource);
        }

        /// <summary>
        /// 最低要求的脚本，用于页面执行后的回退、关闭对话框等
        /// </summary>
        public WebResource MinimumJavascript
        {
            get { return minimumJavascript; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static WebResourceManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton(() => new WebResourceManager(kernel));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        public static void ReleaseInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            kernel.ObjectPool.ReleaseSingleton<WebResourceManager>();
        }
    }
}
