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
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("f2d67403-76ab-4983-8d45-35dc2b0ffcee")] //0374d6f2ab7683498d4535dc2b0ffcee
    sealed class GetMetaCss: AbstractAsyncHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            IMetaCssItemService service = RunningContext.Service<IMetaCssItemService>();

            string hash = service.Hash;
            if (EnableETag(hash))
            {
                return;
            }

            StringBuilder builder = new StringBuilder();
            foreach(MetaCssItem cssItem in service.Items)
            {
                builder.AppendLine(CssParser.InternalProcessUrl(RunningContext, Request, cssItem.Content).Replace("$", cssItem.Name));
            }

            await ReturnCss(builder.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="writer"></param>
        public static void Write(IRunningContext runningContext, HttpRequest httpRequest, HtmlWriter writer)
        {
            ArgumentValidation.CheckNull(nameof(writer), writer);

            Kernel kernel = runningContext.Kernel;
            IMetaCssItemService service = runningContext.Service<IMetaCssItemService>();
            if (!service.IsEmpty)
            {
                writer.RenderLinkStyleSheet(UrlBuilder.Create<GetMetaCss>(kernel).Add(service.Hash, null).ToAbsoluteUrl(runningContext, httpRequest));
                writer.WriteLine();
            }
        }
    }
}
