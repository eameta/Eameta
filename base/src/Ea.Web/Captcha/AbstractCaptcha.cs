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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Ea.Web.Captcha
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractCaptcha : AbstractHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="responseModel"></param>
        /// <returns></returns>
        protected JsonDictionary BuildJson(ResponseModel responseModel)
        {
            JsonDictionary json = new JsonDictionary();

            if (!string.IsNullOrEmpty(responseModel.getRepCode()))
            {
                json.Add("repCode", responseModel.getRepCode());
            }

            json.AddIfNotNullOrEmpty("repMsg", responseModel.getRepMsg());

            object data;
            if ((data = responseModel.getRepData()) == null)
            {
                return json;
            }

            CaptchaVO captchaVO = data as CaptchaVO;
            if (captchaVO == null)
            {
                return json;
            }

            JsonDictionary dataJson = BuildJson(captchaVO);

            if (dataJson.Count > 0)
            {
                json.Add("repData", dataJson);
            }

            return json;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="captchaVO"></param>
        /// <returns></returns>
        protected JsonDictionary BuildJson(CaptchaVO captchaVO)
        {
            JsonDictionary dataJson = new JsonDictionary();

            if (captchaVO.getOriginalImageBase64() != null)
            {
                dataJson.Add("originalImageBase64", captchaVO.getOriginalImageBase64());
            }

            if (captchaVO.getJigsawImageBase64() != null)
            {
                dataJson.Add("jigsawImageBase64", captchaVO.getJigsawImageBase64());
            }

            if (captchaVO.getSecretKey() != null)
            {
                dataJson.Add("secretKey", captchaVO.getSecretKey());
            }

            if (captchaVO.getToken() != null)
            {
                dataJson.Add("token", captchaVO.getToken());
            }

            return dataJson;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetRemoteId()
        {
            HttpRequest request = Request;
            string xfwd = request.Headers["X-Forwarded-For"];
            string ip = GetRemoteIpFromXfwd(xfwd);
            string ua = request.UserAgent ?? ""; // 处理UserAgent可能为null的情况

            if (!string.IsNullOrEmpty(ip))
            {
                return ip + ua;
            }
            return request.Client.Ip + ua;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xfwd"></param>
        /// <returns></returns>
        private static string GetRemoteIpFromXfwd(string xfwd)
        {
            if (!string.IsNullOrEmpty(xfwd))
            {
                string[] ipList = xfwd.Split(',');
                if (ipList.Length > 0)
                {
                    return ipList[0].Trim();
                }
            }
            return null;
        }
    }
}
