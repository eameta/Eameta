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

using Ea.Logging;
using Ea.Security;
using Ea.Text;
using Ea.Web.Resource;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ScriptResource
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly string content;
        private readonly string hash;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="assembly"></param>
        /// <param name="attribute"></param>
        internal ScriptResource(IRunningContext runningContext, Assembly assembly, ScriptResourceAttribute attribute)
        {
            Assembly = assembly;
            Name = attribute.ResourceName;
            ResourceKey = WebResource.InternalBuildKey(assembly, attribute.ResourceName);
            Type = attribute.Type;

            List<string> requireList = new List<string>();
            if(attribute.Requires != null)
            {
                requireList.AddRange(attribute.Requires);
            }
            if (attribute.RequireTypes != null)
            {
                foreach(Type requireType in attribute.RequireTypes)
                {
                    requireList.Add(requireType.FullName);
                }
            }
            if (requireList.Count > 0)
            {
                Requires = requireList.AsReadOnly();
            }

            if(attribute.Children != null && attribute.Children.Length > 0)
            {
                Children = new List<string>(attribute.Children).AsReadOnly();
            }

            content = InnerRead(runningContext);
            hash = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, content);
        }

        /// <summary>
        /// 资源标识
        /// </summary>
        public string ResourceKey
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public ScriptType Type
        {
            get;
        }

        /// <summary>
        /// 所属程序集
        /// </summary>
        public Assembly Assembly
        {
            get;
        } 

        /// <summary>
        /// 资源名称
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<string> Requires
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<string> Children
        {
            get;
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
        /// <param name="runningContext"></param>
        public string GetContent(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return WebConfigurationSection.GetCurrent().DebugResource ? InnerRead(runningContext) : content;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public string GetHash(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return WebConfigurationSection.GetCurrent().DebugResource
                         ? HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, InnerRead(runningContext))
                         : hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public string GetUrl(IRunningContext runningContext, HttpRequest httpRequest)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return WebResourceManager.GetInstance(runningContext.Kernel).Get(ResourceKey).GetUrl(runningContext, httpRequest.PathBase);
        }

        /// <summary>
        /// 写入跟踪信息，一般用于诊断
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        internal void WriteInspect(IRunningContext runningContext, StringBuilder builder)
        {
            Kernel kernel = runningContext.Kernel;

            builder.AppendFormat("[{0}]{1}({2})", Type, Name, Assembly.GetName().Name).AppendLine();

            if (!kernel.Properties.ConfigurationSection.Debug)
            {
                return;
            }

            WebResourceManager manager = WebResourceManager.GetInstance(kernel);
            WebResource webResource = manager.Get(ResourceKey);
            if (webResource.IsVirtual)
            {
                // 虚拟资源没有源文件
                builder.Append("    Virtual: ").AppendLine(webResource.ReaderType == null ? String.Empty : webResource.ReaderType.FullName);
                return;
            }

            string sourceFilePath = webResource.GetSourceFilePath(kernel, NullLogger.Instance);
            if (sourceFilePath != null)
            {
                builder.Append("    ").AppendLine(sourceFilePath);
            }
            else
            {
                webResource.GetSourceFilePath(kernel, new InterceptLogger(NullLogger.Instance, builder));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private string InnerRead(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;

            StringBuilder builder = new StringBuilder();

            WebResourceManager manager = WebResourceManager.GetInstance(kernel);
            WebResource webResource = manager.Get(ResourceKey);
            if (webResource.Compressed != null)
            {
                builder.AppendLine().Append("// ").Append(webResource.Compressed.ResourceName).AppendLine();
                builder.Append(webResource.Compressed.ReadManifestResourceString(kernel));
            }
            else
            {
                builder.AppendLine().Append("// ").Append(webResource.ResourceName).AppendLine();
                string content = webResource.ReadManifestResourceString(kernel);
                if (!WebConfigurationSection.GetCurrent().DebugResource)
                {
                    try
                    {
                        content = JsMin.Minify(content);
                    }
                    catch (Exception ex)
                    {
                        Logger.Error($"Fail to minify {webResource.ResourceName}.", ex);
                    }
                }
                builder.Append(content);
            }

            if (Children == null)
            {
                return builder.ToString();
            }

            // 合并子成员
            string prefix = Path.GetFileNameWithoutExtension(Name);
            string extension = Path.GetExtension(Name);
            foreach (string child in Children)
            {
                // 获取子成员的资源全名，以.为前缀的子成员为绝对路径资源，不使用父资源的前缀
                string childFullName = child.StartsWith(".")
                                                  ? string.Concat(child[1..], extension)
                                                  : string.Concat(prefix, ".", child, extension);
                WebResource childWebResource = manager.GetByName(childFullName);
                if (childWebResource.Compressed != null)
                {
                    builder.AppendLine().Append("// ").Append(childWebResource.Compressed.ResourceName).AppendLine();
                    builder.AppendLine(childWebResource.Compressed.ReadManifestResourceString(kernel));
                }
                else
                {
                    builder.AppendLine().Append("// ").Append(childWebResource.ResourceName).AppendLine();
                    string content = childWebResource.ReadManifestResourceString(kernel);
                    if (!WebConfigurationSection.GetCurrent().DebugResource)
                    {
                        try
                        {
                            content = JsMin.Minify(content);
                        }
                        catch (Exception ex)
                        {
                            Logger.Error($"Fail to minify {childWebResource.ResourceName}.", ex);
                        }
                    }
                    builder.AppendLine(content);
                }
            }
            return builder.ToString();
        }
    }
}
