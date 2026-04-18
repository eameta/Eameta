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
using System.Reflection;
using System.Text;
using Ea.Data.Graphic;
using Ea.Json;
using Ea.Extensive;
using Ea.Logging;
using Ea.Security;
using Ea.Web.Properties;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ScriptResourceManager
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly List<ScriptResource> publics = new List<ScriptResource>();
        private readonly Dictionary<string, ScriptResource> dictionary = new Dictionary<string, ScriptResource>();
        private readonly Dictionary<Type, ScriptResource> typeDictionary = new Dictionary<Type, ScriptResource>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        private ScriptResourceManager(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            Graph<string> graph = new Graph<string>();

            // 加入所有嵌入资源方式的脚本资源
            foreach (Addin addin in kernel.Addin.GetAddins(AddinTypes.Web))
            {
                foreach (ScriptResourceAttribute attr in addin.Assembly.GetCustomAttributes(typeof (ScriptResourceAttribute), false))
                {
                    ScriptResource resource = new ScriptResource(runningContext, addin.Assembly, attr);
                    dictionary.Add(resource.Name, resource);
                    if (resource.Type == ScriptType.Module)
                    {
                        // 模块化资源不需要计算依赖关系
                        continue;
                    }

                    graph.Nodes.Add(new Node<string>(resource.Name, resource));
                    if (resource.Requires == null)
                    {
                        continue;
                    }

                    foreach (string require in resource.Requires)
                    {
                        graph.Arcs.Add(new Arc<string>(resource.Name, require));
                    }
                }
            }

            // 加入直接声明的脚本资源
            foreach(ScriptResource resource in kernel.Extension.CreateInstances<ScriptResource>())
            {
                dictionary.Add(resource.Name, resource);
                typeDictionary.Add(resource.GetType(), resource);
                if (resource.Type == ScriptType.Module)
                {
                    // 私有脚本不需要计算依赖关系
                    continue;
                }

                graph.Nodes.Add(new Node<string>(resource.Name, resource));
                if (resource.Requires == null)
                {
                    continue;
                }

                foreach (string require in resource.Requires)
                {
                    graph.Arcs.Add(new Arc<string>(resource.Name, require));
                }
            }

            // 增加必要普通资源对必要重要资源的依赖关系
            foreach (ScriptResource normal in dictionary.Values)
            {
                if (normal.Type == ScriptType.NecessaryNormal)
                {
                    foreach (ScriptResource important in dictionary.Values)
                    {
                        if (important.Type == ScriptType.NecessaryImportant)
                        {
                            graph.Arcs.Add(new Arc<string>(normal.Name, important.Name));
                        }
                    }
                }
            }

            // 分析依赖关系
            List<Node<string>> nodes = graph.PopNonefferentsUntilNotFound();
            if (graph.Nodes.Count > 0)
            {
                throw new ScriptResourceException(Formatter.String(Resources.Ex_Ea_Web_Script_ScriptResourceManager_CircularReference, GetNames(graph.Nodes)));
            }
            foreach (Node<string> node in nodes)
            {
                publics.Add((ScriptResource)node.Data);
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
            foreach(Node<string> node in nodes)
            {
                if(first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(" | ");
                }
                builder.Append(((ScriptResource) node.Data).Name);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public ScriptResource Get(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return dictionary[name];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public ScriptResource Get(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return typeDictionary[type];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="scriptResource"></param>
        /// <returns></returns>
        public bool TryGet(string name, out ScriptResource scriptResource)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return dictionary.TryGetValue(name, out scriptResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="writer"></param>
        public void Write(IRunningContext runningContext, HttpRequest httpRequest, HtmlWriter writer)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(writer), writer);

            foreach (ScriptResource scriptResource in publics)
            {
                using (new PerformanceLog(Logger, $"{nameof(ScriptResourceManager)}.{nameof(Write)}", nameof(ScriptResourceManager)))
                    writer.RenderScript(scriptResource.GetUrl(runningContext, httpRequest));
                writer.WriteLine();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        public void Write(IRunningContext runningContext, JavascriptBuilder builder)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(builder), builder);

            foreach (ScriptResource scriptResource in publics)
            {
                try
                {
                    builder.Append(scriptResource.GetContent(runningContext)).Line();
                }
                catch (Exception ex)
                {
                    builder.Comment(ex);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="writer"></param>
        /// <param name="resourceName"></param>
        public void Write(IRunningContext runningContext, HttpRequest httpRequest, HtmlWriter writer, string resourceName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(writer), writer);
            ArgumentValidation.CheckNull(nameof(resourceName), resourceName);
            writer.RenderScript(dictionary[resourceName].GetUrl(runningContext, httpRequest));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();

            foreach(KeyValuePair<string, ScriptResource> pair in dictionary)
            {
                pair.Value.WriteInspect(runningContext, builder);
            }

            return builder.ToString();
        }

        /// <summary>
        /// 仅供调试情况下使用
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal static ScriptResourceManager GetInstance(IRunningContext runningContext)
        {
            return runningContext.Kernel.ObjectPool.GetSingleton<ScriptResourceManager>(() => new ScriptResourceManager(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal static void ReleaseInstance(IRunningContext runningContext)
        {
            runningContext.Kernel.ObjectPool.ReleaseSingleton<ScriptResourceManager>();
        }
    }
}
