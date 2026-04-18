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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Captcha
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class FrequencyLimitHandler
    {
        public const String LIMIT_KEY = "AJ.CAPTCHA.REQ.LIMIT-{0}-{1}";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheService"></param>
        internal FrequencyLimitHandler()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private CaptchaCacheService GetCacheService(IRunningContext runningContext)
        {
            return runningContext.Service<CaptchaCacheService>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private String getClientCId(CaptchaVO input, String type)
        {
            return String.Format(LIMIT_KEY, type, input.getClientUid());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="d"></param>
        /// <returns></returns>
        public ResponseModel validateGet(IRunningContext runningContext, CaptchaVO d)
        {
            // 无客户端身份标识，不限制
            if (String.IsNullOrEmpty(d.getClientUid()))
            {
                return null;
            }
            String getKey = getClientCId(d, "GET");
            String lockKey = getClientCId(d, "LOCK");
            CaptchaCacheService cacheService = GetCacheService(runningContext);
            // 失败次数过多，锁定
            if (cacheService.Get(lockKey) != null)
            {
                return ResponseModel.errorMsg(RepCodeEnum.API_REQ_LOCK_GET_ERROR);
            }

            long getCounts = cacheService.Increment(getKey, 1L);
            if (getCounts <= 1)
            {
                cacheService.Set(getKey, "1", 60L);
            }
            // 1分钟内请求次数过多 Const.REQ_GET_MINUTE_LIMIT
            if (getCounts > 120)
            {
                return ResponseModel.errorMsg(RepCodeEnum.API_REQ_LIMIT_GET_ERROR);
            }

            // 失败次数验证
            String failKey = getClientCId(d, "FAIL");
            String failCnts = cacheService.Get(failKey);
            // 没有验证失败，通过校验
            if (failCnts == null)
            {
                return null;
            }
            // 1分钟内失败5次 Const.REQ_GET_LOCK_LIMIT
            if (long.Parse(failCnts) > 5)
            {
                // get接口锁定5分钟 Const.REQ_GET_LOCK_SECONDS
                cacheService.Set(lockKey, "1", 300);
                return ResponseModel.errorMsg(RepCodeEnum.API_REQ_LOCK_GET_ERROR);
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="d"></param>
        /// <returns></returns>
        public ResponseModel validateCheck(IRunningContext runningContext, CaptchaVO d)
        {
            // 无客户端身份标识，不限制
            if (String.IsNullOrEmpty(d.getClientUid()))
            {
                return null;
            }
            /*String getKey = getClientCId(d, "GET");
            if(Objects.isNull(cacheService.get(getKey))){
                return ResponseModel.errorMsg(RepCodeEnum.API_REQ_INVALID);
            }*/
            String key = getClientCId(d, "CHECK");
            CaptchaCacheService cacheService = GetCacheService(runningContext);
            long getCounts = cacheService.Increment(key, 1L);
            if (getCounts <= 1)
            {
                cacheService.Set(key, "1", 60L);
            }

            // Const.REQ_CHECK_MINUTE_LIMIT
            if (getCounts > 600)
            {
                return ResponseModel.errorMsg(RepCodeEnum.API_REQ_LIMIT_CHECK_ERROR);
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="d"></param>
        /// <returns></returns>
        public ResponseModel validateVerify(IRunningContext runningContext, CaptchaVO d)
        {
            /*String getKey = getClientCId(d, "GET");
            if(Objects.isNull(cacheService.get(getKey))){
                return ResponseModel.errorMsg(RepCodeEnum.API_REQ_INVALID);
            }*/
            String key = getClientCId(d, "VERIFY");
            CaptchaCacheService cacheService = GetCacheService(runningContext);
            long getCounts = cacheService.Increment(key, 1L);
            if (getCounts <= 1)
            {
                cacheService.Set(key, "1", 60L);
            }
            // Const.REQ_VALIDATE_MINUTE_LIMIT
            if (getCounts > 600)
            {
                return ResponseModel.errorMsg(RepCodeEnum.API_REQ_LIMIT_VERIFY_ERROR);
            }
            return null;
        }
    }
}
