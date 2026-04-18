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
    [GuidAttribute("f1d67403-9dfd-4d00-96ab-2d63601535d5")] //0374d6f1fd9d004d96ab2d63601535d5
    sealed class GetEnumCss: AbstractAsyncHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            EnumCssNameManager manager = RunningContext.Service<ICssService>().EnumCssNames;

            string hash = manager.Hash;
            if (EnableETag(hash))
            {
                return;
            }

            await ReturnCss(manager.GetContent(RunningContext, Request));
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
            EnumCssNameManager manager = runningContext.Service<ICssService>().EnumCssNames;

            writer.RenderLinkStyleSheet(UrlBuilder.Create<GetEnumCss>(kernel).Add(manager.Hash, null).ToAbsoluteUrl(runningContext, httpRequest));
            writer.WriteLine();

            if (!string.IsNullOrEmpty(manager.Log))
            {
                writer.WriteComment(manager.Log);
            }
        }
    }
}
