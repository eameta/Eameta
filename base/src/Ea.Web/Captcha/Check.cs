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

using Ea.Web.Authorization;
using Ea.Captcha;
using Ea.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace Ea.Web.Captcha
{
    /// <summary>
    /// 验证滑动结果
    /// </summary>
    [ModuleCheckSkip]
    [GuidAttribute("1b259803-843b-428e-8ddb-7678cbac059b")] //0398251b3b848e428ddb7678cbac059b
    public sealed class Check : AbstractCaptcha
    {
        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            JsonObject input = ReadPostJsonInput<JsonObject>();

            CaptchaVO captchaVO = new CaptchaVO();
            if (input.ContainsKey("captchaType"))
            {
                captchaVO.setCaptchaType(input.GetValue<string>("captchaType"));
            }

            if (input.ContainsKey("pointJson"))
            {
                captchaVO.setPointJson(input.GetValue<string>("pointJson"));
            }

            if (input.ContainsKey("token"))
            {
                captchaVO.setToken(input.GetValue<string>("token"));
            }

            if (input.ContainsKey("clientUid"))
            {
                captchaVO.setClientUid(input.GetValue<string>("clientUid"));
            }

            if (input.ContainsKey("ts"))
            {
                captchaVO.setTs(input.GetValue<long>("ts"));
            }

            captchaVO.setBrowserInfo(GetRemoteId());

            ICaptchaProvider captchaProvider = CaptchaManager.GetInstance(RunningContext).GetProvider();
            ResponseModel responseModel = captchaProvider.check(RunningContext, captchaVO);
            ReturnJson(BuildJson(responseModel).ToJsonString());
        }
    }
}
