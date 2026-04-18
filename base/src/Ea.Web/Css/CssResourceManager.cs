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
using System.Text;
using Ea.Data.Graphic;
using Ea.Extensive;
using Ea.Web.Properties;
using Microsoft.AspNetCore.Http;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CssResourceManager
    {
        private readonly Dictionary<string, CssResource> dictionary = new Dictionary<string, CssResource>();
        private readonly List<CssResource> publics = new List<CssResource>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        private CssResourceManager(IRunningContext runningContext)
        {
            Graph<string> graph = new Graph<string>();

            foreach (Addin addin in runningContext.Kernel.Addin.GetAddins(AddinTypes.Web))
            {
                foreach (CssResourceAttribute attr in addin.Assembly.GetCustomAttributes(typeof(CssResourceAttribute), false))
                {
                    CssResource resource = new CssResource(runningContext, addin.Assembly, attr);
                    dictionary.Add(resource.ResourceName, resource);

                    if (resource.Type == CssType.Private)
                    {
                        continue;
                    }

                    graph.Nodes.Add(new Node<string>(resource.ResourceName, resource));
                    if (resource.Requires != null)
                    {
                        foreach (string require in resource.Requires)
                        {
                            graph.Arcs.Add(new Arc<string>(resource.ResourceName, require));
                        }
                    }
                }
            }

            // 增加可选资源对必要资源的依赖关系
            foreach (CssResource optional in dictionary.Values)
            {
                if (optional.Type == CssType.Optional)
                {
                    foreach (CssResource necessary in dictionary.Values)
                    {
                        if (necessary.Type == CssType.NecessaryImportant || necessary.Type == CssType.NecessaryNormal)
                        {
                            graph.Arcs.Add(new Arc<string>(optional.ResourceName, necessary.ResourceName));
                        }
                    }
                }
            }

            // 增加必要普通资源对必要重要资源的依赖关系
            foreach (CssResource normal in dictionary.Values)
            {
                if (normal.Type == CssType.NecessaryNormal)
                {
                    foreach (CssResource important in dictionary.Values)
                    {
                        if (important.Type == CssType.NecessaryImportant)
                        {
                            graph.Arcs.Add(new Arc<string>(normal.ResourceName, important.ResourceName));
                        }
                    }
                }
            }


            // 分析依赖关系
            List<Node<string>> nodes = graph.PopNonefferentsUntilNotFound();
            if (graph.Nodes.Count > 0)
            {
                throw new CssException(Formatter.String( Resources.Ex_Ea_Web_Css_CssResourceManager_CircularReference, GetNames(graph.Nodes)));
            }

            foreach (Node<string> node in nodes)
            {
                CssResource cssResource = (CssResource) node.Data;
                if (cssResource.Type != CssType.Optional)
                {
                    publics.Add(cssResource);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nodes"></param>
        /// <returns></returns>
        private static string GetNames(IEnumerable<Node<string>> nodes)
        {
            bool first = true;
            StringBuilder builder = new StringBuilder();
            foreach (Node<string> node in nodes)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(" | ");
                }
                builder.Append(node.Key);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        /// <returns></returns>
        internal CssResource InternalGet(string resourceName)
        {
            try
            {
                return dictionary[resourceName];
            }
            catch(KeyNotFoundException ex)
            {
                throw new CssException(Formatter.String(Resources.Ex_Ea_Web_Css_CssResourceManager_KeyNotFound, resourceName), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="writer"></param>
        internal void WritePublic(IRunningContext runningContext, HttpRequest httpRequest, HtmlWriter writer)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(writer);
#endif
            foreach (CssResource cssResource in publics)
            {
                writer.RenderLinkStyleSheet(cssResource.InternalGetUrl(runningContext, httpRequest));
                writer.WriteLine();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="builder"></param>
        internal void WritePublic(IRunningContext runningContext, HttpRequest httpRequest, StringBuilder builder)
        {
            foreach (CssResource cssResource in publics)
            {
                builder.Append(cssResource.GetContent(runningContext, httpRequest));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        internal void WritePublicHash(IRunningContext runningContext, StringBuilder builder)
        {
            foreach (CssResource cssResource in publics)
            {
                builder.AppendLine(cssResource.GetHash(runningContext));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="writer"></param>
        /// <param name="resourceName"></param>
        /// <param name="newLine"></param>
        public void Write(IRunningContext runningContext, HttpRequest httpRequest, HtmlWriter writer, string resourceName, bool newLine)
        {
            CssResource cssResource = InternalGet(resourceName);
            writer.RenderLinkStyleSheet(cssResource.InternalGetUrl(runningContext, httpRequest));
            if (newLine)
            {
                writer.WriteLine();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static CssResourceManager GetInstance(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Kernel.ObjectPool.GetSingleton<CssResourceManager>(() => new CssResourceManager(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public static void ReleaseInstance(IRunningContext runningContext)
        {
            runningContext.Kernel.ObjectPool.ReleaseSingleton<CssResourceManager>();
        }
    }
}
