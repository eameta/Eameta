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

using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Ea.Logging;
using Ea.Web.Responsive;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("8e996c03-a741-4fdb-ad5a-d6dafeef6107")] //036c998e41a7db4fad5ad6dafeef6107
    internal sealed class GetMetaJsLang : AbstractAsyncHttpHandler
    {
        public const string PARAM_CULTRUE = "culture";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="errorBuilder"></param>
        /// <returns></returns>
        internal static string GetUrl(IRunningContext runningContext, HttpRequest httpRequest, StringBuilder errorBuilder)
        {
            JavascriptLang lang = runningContext.Service<IJavascriptMetaLangService>().GetLang(CultureInfo.CurrentUICulture);
            if (!string.IsNullOrEmpty(lang.Error))
            {
                errorBuilder.AppendLine(lang.Error);
            }
            return new UrlBuilder(Responder.Get<GetMetaJsLang>(runningContext))
                .Add(PARAM_CULTRUE, lang.Culture.Name)
                .Add(lang.Hash, null)
                .ToAbsoluteUrl(runningContext, httpRequest);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            CultureInfo culture = CultureInfo.GetCultureInfo(QueryString.GetString(PARAM_CULTRUE));
            JavascriptLang lang = Service<IJavascriptMetaLangService>().GetLang(culture);

            string hash = lang.Hash;
            if (EnableETag(hash))
            {
                return;
            }

            await ReturnJavascript(lang.Content);
        }
    }
}