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
            JsonDictionary input = ReadPostJsonInput<JsonDictionary>();

            CaptchaVO captchaVO = new CaptchaVO();
            if (input.Contains("captchaType"))
            {
                captchaVO.setCaptchaType(input.GetValue<string>("captchaType"));
            }

            if (input.Contains("pointJson"))
            {
                captchaVO.setPointJson(input.GetValue<string>("pointJson"));
            }

            if (input.Contains("token"))
            {
                captchaVO.setToken(input.GetValue<string>("token"));
            }

            if (input.Contains("clientUid"))
            {
                captchaVO.setClientUid(input.GetValue<string>("clientUid"));
            }

            if (input.Contains("ts"))
            {
                captchaVO.setTs(input.GetValue<long>("ts"));
            }

            captchaVO.setBrowserInfo(GetRemoteId());

            ICaptchaProvider captchaProvider = CaptchaManager.GetInstance(RunningContext).GetProvider();
            ResponseModel responseModel = captchaProvider.check(RunningContext, captchaVO);
            ReturnJson(BuildJson(responseModel).ToString());
        }
    }
}
