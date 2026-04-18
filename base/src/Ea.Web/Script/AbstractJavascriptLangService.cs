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
using System.Globalization;
using System.Reflection;
using System.Text;
using Ea.Data;
using Ea.Json;
using Ea.Logging;
using Ea.Security;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractJavascriptLangService : AbstractJavascriptService, IJavascriptLangService
    {
        private Dictionary<string, JavascriptLang> langs;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        /// <returns></returns>
        public JavascriptLang GetLang(CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(culture), culture);
            JavascriptLang lang;
            if (langs.TryGetValue(culture.Name, out lang))
            {
                return lang;
            }
            return CreateEmpty(culture);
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
        protected abstract ICollection<IJavascriptLangProvider> GetProviders(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        /// <returns></returns>
        private JavascriptLang CreateEmpty(CultureInfo culture)
        {
            string emptyContent = String.Format("var {0} = {{}};", VariableName);
            string error = String.Format("Fail to get javascript language by {0} ({1}).", culture, GetType());
            return new JavascriptLang(culture, emptyContent, HashUtil.Compute(HashType.Sha1, BinaryFormatType.Base32, emptyContent), error);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            langs = new Dictionary<string, JavascriptLang>();

            StringBuilder errorBuilder = new StringBuilder();
            foreach(CultureInfo culture in runningContext.Kernel.Properties.Loading.Culture.UiCultureInfos)
            {
                JavascriptLang lang = Load(runningContext, culture);
                langs.Add(culture.Name, lang);
                if (!String.IsNullOrEmpty(lang.Error))
                {
                    errorBuilder.AppendLine(culture.Name).AppendLine(new string('=', 16)).AppendLine(lang.Error);
                }
            }

            return errorBuilder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        private JavascriptLang Load(IRunningContext runningContext, CultureInfo culture)
        {
            Hasher hasher = new Hasher(HashType.Sha1);

            JavascriptBuilder builder = new JavascriptBuilder();
            InterceptLogger interceptLogger = new InterceptLogger(Logger);

            // 元数据型常量
            builder.Line().Append(Write(hasher, "var " + VariableName + " = "));
            string json = Combine(runningContext, GetProviders(runningContext), culture, interceptLogger).ToString();
            builder.Append(Write(hasher, json)).Semicolon();

            string content = builder.ToString();
            string hash = hasher.End().GetHash(BinaryFormatType.ZBase32);
            string error = null;
            if (!interceptLogger.IsEmpty)
            {
                error = interceptLogger.ToString();
            }

            return new JavascriptLang(culture, content, hash, error);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="providers"></param>
        /// <param name="culture"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        protected static JsonDictionary Combine(IRunningContext runningContext, IEnumerable<IJavascriptLangProvider> providers, CultureInfo culture, ILogger logger)
        {
            JsonDictionary root = new JsonDictionary();
            foreach (IJavascriptLangProvider provider in providers)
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

                    foreach (KeyValuePair<string, JsonObject> item in provider.Create(runningContext, culture))
                    {
                        currentRoot.Add(item.Key, item.Value);
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(String.Format("Fail to invoke Provider {0}.", provider.GetType()), ex);
                    // 忽略错误，尽可能正常生成脚本
                }
            }

            return root;
        }
    }
}
