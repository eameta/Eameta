using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Captcha
{
    /// <summary>
    /// 
    /// </summary>
    public interface ICaptchaProvider
    {
        /// <summary>
        /// 获取验证码
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="captchaVO"></param>
        /// <returns></returns>
        ResponseModel get(IRunningContext runningContext, CaptchaVO captchaVO);

        /// <summary>
        /// 核对验证码(前端)
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="captchaVO"></param>
        /// <returns></returns>
        ResponseModel check(IRunningContext runningContext, CaptchaVO captchaVO);

        /// <summary>
        /// 二次校验验证码(后端)
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="captchaVO"></param>
        /// <returns></returns>
        ResponseModel verification(IRunningContext runningContext, CaptchaVO captchaVO);
    }
}
