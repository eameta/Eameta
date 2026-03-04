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
