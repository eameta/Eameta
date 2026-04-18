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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Ea.Security;
using Ea.Web.Resource;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CssResource
    {
        private readonly Assembly assembly;
        private readonly string resourceName;
        private readonly CssType type;
        private readonly IList<string> requires;
        private readonly IList<string> children;
        private readonly string resourceKey;

        private readonly string content;
        private readonly string hash;

        private readonly ConcurrentDictionary<string, string> resolveds;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="assembly"></param>
        /// <param name="attribute"></param>
        internal CssResource(IRunningContext runningContext, Assembly assembly, CssResourceAttribute attribute)
        {
#if DEBUG
            Debug.AssertIsNotNull(assembly);
            Debug.AssertIsNotNull(attribute);
#endif

            this.assembly = assembly;
            resourceName = attribute.ResourceName;
            type = attribute.Type;
            resourceKey = WebResource.InternalBuildKey(assembly, resourceName);

            if(attribute.Requires != null)
            {
                requires = new List<string>(attribute.Requires).AsReadOnly();
            }

            if (attribute.Children != null && attribute.Children.Length > 0)
            {
                children = new List<string>(attribute.Children).AsReadOnly();
            }

            content = InnerRead(runningContext);
            hash = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, content);
            resolveds = new ConcurrentDictionary<string, string>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="disableCache"></param>
        /// <returns></returns>
        private string BuildContent(IRunningContext runningContext, HttpRequest httpRequest, bool disableCache)
        {
            if (disableCache)
            {
                return CssParser.InternalProcessUrl(runningContext, httpRequest, InnerRead(runningContext));
            }

            return resolveds.GetOrAdd(httpRequest.PathBase, (_) => CssParser.InternalProcessUrl(runningContext, httpRequest, content));
        }

        /// <summary>
        /// 
        /// </summary>
        public CssType Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Assembly Assembly
        {
            get { return assembly; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ResourceName
        {
            get { return resourceName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ResourceKey
        {
            get { return resourceKey; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Encoding Encoding
        {
            get { return Encoding.UTF8; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<string> Requires
        {
            get { return requires; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        public string GetContent(IRunningContext runningContext, HttpRequest httpRequest)
        {
            if (httpRequest == null)
            {
                return content;
            }
            // 调试情况下不使用缓存
            return BuildContent(runningContext, httpRequest, runningContext.Kernel.Properties.ConfigurationSection.Debug);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public string GetHash(IRunningContext runningContext)
        {
            // 调试情况下不使用缓存
            return runningContext.Kernel.Properties.ConfigurationSection.Debug ? HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, InnerRead(runningContext)) : hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        internal string InternalGetUrl(IRunningContext runningContext, HttpRequest httpRequest)
        {
            return WebResourceManager.GetInstance(runningContext.Kernel).Get(ResourceKey).GetUrl(runningContext, httpRequest.PathBase);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        private string InnerRead(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            StringBuilder builder = new StringBuilder();

            WebResourceManager manager = WebResourceManager.GetInstance(kernel);
            WebResource webResource = manager.Get(ResourceKey);
            builder.Append(webResource.ReadManifestResourceString(kernel));

            if (children == null)
            {
                return builder.ToString();
            }

            // 合并子成员
            string prefix = Path.GetFileNameWithoutExtension(resourceName);
            string extension = Path.GetExtension(resourceName);
            foreach (string child in children)
            {
                // 获取子成员的资源全名，以.为前缀的子成员为绝对路径资源，不使用父资源的前缀
                string childFullName = child.StartsWith(".")
                                                  ? string.Concat(child.Substring(1), extension)
                                                  : string.Concat(prefix, ".", child, extension);
                string childContent = WebResource.ReadManifestResourceString(kernel, Assembly, childFullName, webResource.Encoding);
                if (childContent != null)
                {
                    builder.AppendLine().Append("/* ").Append(childFullName).AppendLine(" */")
                        .Append(childContent);
                }
            }

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="responderType"></param>
        /// <returns></returns>
        internal static List<string> InternalParseReferences(Type responderType)
        {
            List<string> results = new List<string>();
            foreach(CssResourceReferenceAttribute attr in responderType.GetCustomAttributes(typeof(CssResourceReferenceAttribute), true))
            {
                results.Add(attr.ResourceName);
            }
            return CUtil.Unique(results);
        }
    }
}
