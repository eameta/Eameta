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
using System.Linq;
using System.Reflection;
using System.Security.Policy;
using Ea.Data;
using Ea.Json;
using Ea.Logging;
using Ea.Security;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractJavascriptConstService : AbstractJavascriptService, IJavascriptConstantService
    {
        private ConcurrentDictionary<string, string> pathBaseDict;
        private string hash;
        private string error;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        public string GetContent(IRunningContext runningContext, HttpRequest httpRequest)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(httpRequest), httpRequest);
            return pathBaseDict.GetOrAdd(httpRequest.PathBase, (_) => BuildContent(runningContext, httpRequest));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        private string BuildContent(IRunningContext runningContext, HttpRequest httpRequest)
        {
            JavascriptBuilder builder = new JavascriptBuilder().Line().Append("var " + VariableName + " = ");
            JsonDictionary json = Combine(runningContext, GetProviders(runningContext), httpRequest);
            builder.Append(json.ToString()).Semicolon();
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get { return hash; }
        }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Error
        {
            get { return error; }
        }

        /// <summary>
        /// 变量名称
        /// </summary>
        protected abstract string VariableName { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract ICollection<IJavascriptConstantProvider> GetProviders(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            pathBaseDict = new ConcurrentDictionary<string, string>();

            Hasher hasher = new Hasher(HashType.Sha1);
            hasher.Write(runningContext.Kernel.Properties.EraConfigAddinsHash);
            foreach (IJavascriptConstantProvider provider in GetProviders(runningContext))
            {
                hasher.Write(provider.GetType().FullName);
                if (provider is IJavascriptMetaConstantProvider metaConstantProvider)
                {
                    hasher.Write(metaConstantProvider.GetHash(runningContext));
                }
            }

            hash = hasher.End().GetHash(BinaryFormatType.ZBase32);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="providers"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        protected static JsonDictionary Combine(IRunningContext runningContext, IEnumerable<IJavascriptConstantProvider> providers, HttpRequest httpRequest)
        {
            JsonDictionary root = new JsonDictionary();
            foreach (IJavascriptConstantProvider provider in providers)
            {
                try
                {
                    Type[] serviceTypes = provider.ServiceTypes;
                    if (serviceTypes != null)
                    {
                        //requires.AddRange(serviceTypes);
                    }

                    JsonDictionary currentRoot = root;
                    foreach (string name in provider.Names)
                    {
                        JsonDictionary jsonDictionary;
                        if (!currentRoot.TryGet(name, out jsonDictionary))
                        {
                            jsonDictionary = new JsonDictionary();
                            currentRoot.Add(name, jsonDictionary);
                        }
                        currentRoot = jsonDictionary;
                    }

                    foreach (KeyValuePair<string, JsonObject> item in provider.Create(runningContext, httpRequest))
                    {
                        currentRoot.Add(item.Key, item.Value);
                    }
                }
                catch(Exception ex)
                {
                    // 忽略错误，尽可能正常生成脚本
                    Logger.Error($"Failed to process {provider.GetType()}(Name={string.Join('.', provider.Names)}).", ex);
                }
            }

            return root;
        }
    }
}
