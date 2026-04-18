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

using Ea.Captcha;
using Ea.Json;
using Ea.Web.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Captcha
{
    /// <summary>
    /// 获取滑动验证图片
    /// </summary>
    [ModuleCheckSkip]
    [GuidAttribute("1b259803-ec0e-4008-8529-ec4d82cc0758")] //0398251b0eec08408529ec4d82cc0758
    public sealed class Get : AbstractCaptcha
    {
        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            JsonDictionary input = ReadPostJsonInput<JsonDictionary>();

            CaptchaVO captchaVO = new CaptchaVO();
            captchaVO.setCaptchaType(input.GetValue<string>("captchaType"));
            captchaVO.setClientUid(input.GetValue<string>("clientUid"));
            captchaVO.setTs(input.GetValue<long>("ts"));
            captchaVO.setBrowserInfo(GetRemoteId());
            ICaptchaProvider captchaProvider = CaptchaManager.GetInstance(RunningContext).GetProvider();
            ResponseModel responseModel = captchaProvider.get(RunningContext, captchaVO);
            ReturnJson(BuildJson(responseModel).ToString());
        }
    }
}
