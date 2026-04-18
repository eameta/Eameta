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

using Ea.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("c5c78203-bc30-45a0-a107-b3d6004f9861")] //0382c7c530bca045a107b3d6004f9861
    internal sealed class GetIcons : AbstractHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static UrlBuilder GetUrlBuilder(IRunningContext runningContext)
        {
            return UrlBuilder.Create<GetIcons>(runningContext.Kernel).Add("hash", runningContext.Service<IIconService>().Hash);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            HttpResponse response = Response;

            string hash = Service<IIconService>().Hash;
            if (EnableETag(hash))
            {
                return;
            }

            JsonDictionary json = new JsonDictionary();
            foreach(Icon icon in Service<IIconService>().GetAll())
            {
                json.Add(icon.Key.ToString(), icon.GetHtml());
            }
            response.EnableCache(true);
            ReturnJavascript(new JavascriptBuilder().Append("var $ea_icons=").Append(json).Append(";").ToString());
        }
    }
}
