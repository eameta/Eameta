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
    [GuidAttribute("f2d67403-9379-492e-96bc-f02833ef3dc4")] //0374d6f279932e4996bcf02833ef3dc4
    sealed class GetGlobalCss: AbstractAsyncHttpHandler
    {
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
            GlobalCss globalCss = runningContext.Service<ICssService>().GlobalCss;
            writer.RenderLinkStyleSheet(UrlBuilder.Create<GetGlobalCss>(kernel).Add(globalCss.Hash, null).ToAbsoluteUrl(runningContext, httpRequest));
        }

        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            GlobalCss globalCss = Service<ICssService>().GlobalCss;

            string hash = globalCss.Hash;
            if (EnableETag(hash))
            {
                return;
            }

            await ReturnCss(globalCss.GetContent(RunningContext, Request));
        }
    }
}
