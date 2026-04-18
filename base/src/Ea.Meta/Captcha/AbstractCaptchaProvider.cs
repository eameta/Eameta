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

using Ea.Security;
using SixLabors.Fonts;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Captcha
{
    /// <summary>
    /// Completely Automated Public Turing test to tell Computers and Humans Apart；全自动区分电脑与人类的图灵测试
    /// </summary>
    public abstract class AbstractCaptchaProvider: ICaptchaProvider
    {
        protected static readonly String IMAGE_TYPE_PNG = "png";

	    protected static int HAN_ZI_SIZE = 25;

        protected static int HAN_ZI_SIZE_HALF = HAN_ZI_SIZE / 2;
        //check校验坐标
        protected static String REDIS_CAPTCHA_KEY = "RUNNING:CAPTCHA:{0}";

        //后台二次校验坐标
        protected static String REDIS_SECOND_CAPTCHA_KEY = "RUNNING:CAPTCHA:second-{0}";

        protected static long EXPIRESIN_SECONDS = 2 * 60L;

        protected static long EXPIRESIN_THREE = 3 * 60L;

        protected static String waterMark = "Captcha";

        protected Font waterMarkFont = SystemFonts.CreateFont("Arial", 12);//水印字体

        protected static String slipOffset = "5";

        protected static Boolean captchaAesStatus = true;

        protected static int captchaInterferenceOptions = 1;
        private static FrequencyLimitHandler limitHandler;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal virtual void Initialize(IRunningContext runningContext)
        {
            // 启动缓存服务
            runningContext.Service<CaptchaCacheService>();
            limitHandler = new FrequencyLimitHandler();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="captchaVO"></param>
        /// <returns></returns>
        public virtual ResponseModel get(IRunningContext runningContext, CaptchaVO captchaVO)
        {
            if (limitHandler != null)
            {
                captchaVO.setClientUid(getValidateClientId(captchaVO));
                return limitHandler.validateGet(runningContext, captchaVO);
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="captchaVO"></param>
        /// <returns></returns>
        public virtual ResponseModel check(IRunningContext runningContext, CaptchaVO captchaVO)
        {
            if (limitHandler != null)
            {
                // 验证客户端
                /* ResponseModel ret = limitHandler.validateCheck(captchaVO);
                 if(!validatedReq(ret)){
                     return ret;
                 }
                 // 服务端参数验证*/
                captchaVO.setClientUid(getValidateClientId(captchaVO));
                return limitHandler.validateCheck(runningContext, captchaVO);
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="captchaVO"></param>
        /// <returns></returns>
        public virtual ResponseModel verification(IRunningContext runningContext, CaptchaVO captchaVO)
        {
            if (captchaVO == null)
            {
                return RepCodeEnum.NULL_ERROR.parseError("captchaVO");
            }
            if (String.IsNullOrEmpty(captchaVO.getCaptchaVerification()))
            {
                return RepCodeEnum.NULL_ERROR.parseError("captchaVerification");
            }
            if (limitHandler != null)
            {
                return limitHandler.validateVerify(runningContext, captchaVO);
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resp"></param>
        /// <returns></returns>
        protected bool validatedReq(ResponseModel resp)
        {
            return resp == null || resp.isSuccess();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        protected String getValidateClientId(CaptchaVO req)
        {
            // 以服务端获取的客户端标识 做识别标志
            if (String.IsNullOrEmpty(req.getBrowserInfo()))
            {
                return HashUtil.Compute(HashType.Md5, BinaryFormatType.Hex, req.getBrowserInfo());
            }
            // 以客户端Ui组件id做识别标志
            if (String.IsNullOrEmpty(req.getClientUid()))
            {
                return req.getClientUid();
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected void afterValidateFail(IRunningContext runningContext, CaptchaVO data)
        {
            if (limitHandler != null)
            {
                // 验证失败 分钟内计数
                String fails = String.Format(FrequencyLimitHandler.LIMIT_KEY, "FAIL", data.getClientUid());
                CaptchaCacheService cs = runningContext.Service<CaptchaCacheService>();
                bool getCountsKeyExists = cs.Exists(fails);
                if (!getCountsKeyExists)
                {
                    cs.Set(fails, "1", 60L);
                }
                cs.Increment(fails, 1L);
            }
        }

        /**
         * 加载resources下的font字体，add by Devli
         * 部署在linux中，如果没有安装中文字段，水印和点选文字，中文无法显示，
         * 通过加载resources下的font字体解决，无需在linux中安装字体
         */
        private void loadWaterMarkFont()
        {
            /*
            try
            {
                if (waterMarkFontStr.toLowerCase().endsWith(".ttf") || waterMarkFontStr.toLowerCase().endsWith(".ttc")
                        || waterMarkFontStr.toLowerCase().endsWith(".otf"))
                {
                    this.waterMarkFont = Font.createFont(Font.TRUETYPE_FONT,
                            getClass().getResourceAsStream("/fonts/" + waterMarkFontStr))
                            .deriveFont(Font.BOLD, HAN_ZI_SIZE / 2);
                }
                else
                {
                    this.waterMarkFont = new Font(waterMarkFontStr, Font.BOLD, HAN_ZI_SIZE / 2);
                }

            }
            catch (Exception e)
            {
                logger.error("load font error:", e);
            }*/
        }

        public static bool base64StrToImage(String imgStr, String path)
        {
            if (imgStr == null)
            {
                return false;
            }

            try
            {
                // 解密
                byte[] b = Convert.FromBase64String(imgStr);
                // 自动创建父目录（无需手动循环创建）
                Directory.CreateDirectory(Path.GetDirectoryName(path));

                // 直接写入文件（无需手动管理流）
                File.WriteAllBytes(path, b);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /**
         * 解密前端坐标aes加密
         *
         * @param point
         * @return
         * @throws Exception
         */
        public virtual String decrypt(String point, String key)
        {
            return AESUtil.AesDecrypt(point, key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        protected static int getEnOrChLength(String s)
        {
            int enCount = 0;
            int chCount = 0;

            foreach (char c in s)
            {
                // 将字符转换为字符串并获取UTF-8字节长度
                int byteLength = Encoding.UTF8.GetByteCount(new[] { c });

                if (byteLength > 1)
                {
                    chCount++;
                }
                else
                {
                    enCount++;
                }
            }

            int chOffset = (HAN_ZI_SIZE / 2) * chCount + 5;
            int enOffset = enCount * 8;

            return chOffset + enOffset;
        }
    }
}
