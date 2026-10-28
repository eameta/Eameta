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

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("e97c9803-c2f2-4d46-9ca1-5c4e3b8e3f01")] //03987ce9f2c2464d9ca15c4e3b8e3f01
    sealed class GetMdiCss: AbstractHttpHandler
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
            MdiCss MdiCss = MetaUtil.GetSingleton<MdiCss>(runningContext);
            if (!string.IsNullOrEmpty(MdiCss.Content))
            {
                writer.RenderLinkStyleSheet(UrlBuilder.Create<GetMdiCss>(kernel).Add(MdiCss.Hash, null).ToAbsoluteUrl(runningContext, httpRequest));
                writer.WriteLine();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            MdiCss MdiCss = MetaUtil.GetSingleton<MdiCss>(RunningContext);

            string hash = MdiCss.Hash;
            if (EnableETag(hash))
            {
                return;
            }

            ReturnCss(CssMin.Minify(MdiCss.GetContent()));
        }
    }
}
