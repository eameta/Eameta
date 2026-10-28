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
    public sealed class Const
    {
        /**
        *滑块底图路径
        */
        public const String ORIGINAL_PATH_JIGSAW = "captcha.captchaOriginalPath.jigsaw";

        /***
         *点选底图路径
         */
        public const String ORIGINAL_PATH_PIC_CLICK = "captcha.captchaOriginalPath.pic-click";

        /***
         *旋转底图路径
         */
        public const String ORIGINAL_PATH_ROTATE = "captcha.captchaOriginalPath.rotate";

        /**
         * 缓存local/redis...
         */
        public const String CAPTCHA_CACHETYPE = "captcha.cacheType";

        /**
         * 右下角水印文字(我的水印)
         */
        public const String CAPTCHA_WATER_MARK = "captcha.water.mark";

        /**
         * 点选文字验证码的文字字体(宋体)
         */
        public const String CAPTCHA_FONT_TYPE = "captcha.font.type";
        public const String CAPTCHA_FONT_STYLE = "captcha.font.style";
        public const String CAPTCHA_FONT_SIZE = "captcha.font.size";

        /**
         * 验证码类型default两种都实例化。
         */
        public const String CAPTCHA_TYPE = "captcha.type";

        /**
         * 滑动干扰项(0/1/2)
         */
        public const String CAPTCHA_INTERFERENCE_OPTIONS = "captcha.interference.options";

        /**
         * 底图自定义初始化
         */
        public const String CAPTCHA_INIT_ORIGINAL = "captcha.init.original";

        /**
         * 滑动误差偏移量
         */
        public const String CAPTCHA_SLIP_OFFSET = "captcha.slip.offset";

        /**
         * aes加密开关
         */
        public const String CAPTCHA_AES_STATUS = "captcha.aes.status";

        /**
         * 右下角水印字体(宋体)
         */
        public const String CAPTCHA_WATER_FONT = "captcha.water.font";

        /**
         * local缓存的阈值
         */
        public const String CAPTCHA_CACAHE_MAX_NUMBER = "captcha.cache.number";

        /**
         * 定时清理过期local缓存，秒
         */
        public const String CAPTCHA_TIMING_CLEAR_SECOND = "captcha.timing.clear";

        /**
         * 历史资源清除开关 0禁用,1 开启
         */
        public const String HISTORY_DATA_CLEAR_ENABLE = "captcha.history.data.clear.enable";

        /**
         * 接口限流开关 0禁用 1启用
         */
        public const String REQ_FREQUENCY_LIMIT_ENABLE = "captcha.req.frequency.limit.enable";

        /**
         * get 接口 一分钟请求次数限制
         */
        public const String REQ_GET_MINUTE_LIMIT = "captcha.req.get.minute.limit";

        /**
         * 验证失败后，get接口锁定时间
         */
        public const String REQ_GET_LOCK_LIMIT = "captcha.req.get.lock.limit";
        /**
         * 验证失败后，get接口锁定时间
         */
        public const String REQ_GET_LOCK_SECONDS = "captcha.req.get.lock.seconds";

        /**
         * verify 接口 一分钟请求次数限制
         */
        public const String REQ_VALIDATE_MINUTE_LIMIT = "captcha.req.verify.minute.limit";
        /**
         * check接口 一分钟请求次数限制
         */
        public const String REQ_CHECK_MINUTE_LIMIT = "captcha.req.check.minute.limit";

        /***
         * 点选文字个数
         */
        public const String CAPTCHA_WORD_COUNT = "captcha.word.count";
    }
}
