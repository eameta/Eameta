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
using System.Text;
using Ea.Security;
using Microsoft.AspNetCore.Http;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class GlobalCss
    {
        CssResourceManager cssResourceManager;
        NecessaryCss necessaryCss;
        EnumCssNameManager enumCssNames;
        MdiCss mdiCss;
        private readonly string hash;
        private readonly ConcurrentDictionary<string, string> resolveds;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="cssResourceManager"></param>
        /// <param name="necessaryCss"></param>
        /// <param name="enumCssNames"></param>
        internal GlobalCss(IRunningContext runningContext, CssResourceManager cssResourceManager, NecessaryCss necessaryCss, EnumCssNameManager enumCssNames, MdiCss mdiCss)
        {
            Kernel kernel = runningContext.Kernel;
            this.cssResourceManager = cssResourceManager;
            this.necessaryCss = necessaryCss;
            this.enumCssNames = enumCssNames;
            this.mdiCss = mdiCss;

            StringBuilder builder = new StringBuilder();
            // 内嵌资源样式
            cssResourceManager.WritePublicHash(runningContext, builder);

            builder.AppendLine(necessaryCss.Hash);

            builder.AppendLine(enumCssNames.Hash);

            // 自定义的样式
            // 致命异常（如：主数据库无法连接时）不加载，尽量保持样式运行正常
            if (kernel.Status != KernelStatus.Fatal)
            {
                foreach (MetaCssItem metaCssItem in runningContext.Service<IMetaCssItemService>().Items)
                {
                    builder.AppendLine(metaCssItem.MetaHash);
                }
            }

            builder.AppendLine(mdiCss.Hash);

            hash = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, builder.ToString());
            resolveds = new ConcurrentDictionary<string, string>();
        }

        /// <summary>
        /// 内嵌资源样式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="cssResourceManager"></param>
        /// <returns></returns>
        private string GetInbuiltResource(IRunningContext runningContext, HttpRequest httpRequest, CssResourceManager cssResourceManager)
        {
            StringBuilder builder = new StringBuilder();
            cssResourceManager.WritePublic(runningContext, httpRequest, builder);
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        private string GetMetaCss(IRunningContext runningContext, HttpRequest httpRequest)
        {
            StringBuilder builder = new StringBuilder();
            foreach (MetaCssItem metaCssItem in runningContext.Service<IMetaCssItemService>().Items)
            {
                if (!string.IsNullOrEmpty(metaCssItem.Content))
                {
                    builder.AppendLine(CssParser.InternalProcessUrl(runningContext, httpRequest, metaCssItem.Content).Replace("$", metaCssItem.Name));
                }
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public string GetContent(IRunningContext runningContext, HttpRequest httpRequest)
        {
            return resolveds.GetOrAdd(httpRequest.PathBase, (_) => BuildContent(runningContext, httpRequest));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        private string BuildContent(IRunningContext runningContext, HttpRequest httpRequest)
        {
            StringBuilder builder = new StringBuilder();

            // 内嵌资源样式
            builder.AppendLine("/*** 内嵌资源样式 ***/");
            builder.AppendLine(CssMin.Minify(GetInbuiltResource(runningContext, httpRequest, cssResourceManager)));

            if (!string.IsNullOrEmpty(necessaryCss.Content))
            {
                builder.AppendLine("/*** 全局样式 ***/");
                builder.AppendLine(CssMin.Minify(necessaryCss.Content));
            }

            builder.AppendLine("/*** 控件内置样式 ***/");
            builder.AppendLine(CssMin.Minify(enumCssNames.GetContent(runningContext, httpRequest)));

            // 自定义的样式
            builder.AppendLine("/*** 控件自定义样式 ***/");
            builder.AppendLine(CssMin.Minify(GetMetaCss(runningContext, httpRequest)));

            string mdiCssContent = mdiCss.GetContent();
            if (!string.IsNullOrEmpty(mdiCssContent))
            {
                builder.AppendLine("/*** 标准页样式 ***/");
                builder.AppendLine(CssMin.Minify(mdiCssContent));
            }

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get { return hash; }
        }
    }
}
