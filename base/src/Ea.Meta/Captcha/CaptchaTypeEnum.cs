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
    public sealed class CaptchaTypeEnum
    {
        /// <summary>
        /// 旋转拼图
        /// </summary>
        public static CaptchaTypeEnum ROTATEPUZZLE = new CaptchaTypeEnum("rotatePuzzle", "旋转拼图");
        /// <summary>
        /// 滑块拼图
        /// </summary>
        public static CaptchaTypeEnum BLOCKPUZZLE = new CaptchaTypeEnum("blockPuzzle", "滑块拼图");
        /// <summary>
        /// 文字点选
        /// </summary>
        public static CaptchaTypeEnum CLICKWORD = new CaptchaTypeEnum("clickWord", "文字点选");
        /// <summary>
        /// 默认
        /// </summary>
        public static CaptchaTypeEnum DEFAULT = new CaptchaTypeEnum("default", "默认");

        /// <summary>
        /// 
        /// </summary>
        private static CaptchaTypeEnum[] values = new CaptchaTypeEnum[] { ROTATEPUZZLE, BLOCKPUZZLE, CLICKWORD, DEFAULT };

        private String codeValue;
        private String codeDesc;

        private CaptchaTypeEnum(String codeValue, String codeDesc)
        {
            this.codeValue = codeValue;
            this.codeDesc = codeDesc;
        }

        public String getCodeValue() { return this.codeValue; }

        public String getCodeDesc() { return this.codeDesc; }

        /// <summary>
        /// 根据codeValue获取枚举
        /// </summary>
        /// <param name="codeValue"></param>
        /// <returns></returns>
        public static CaptchaTypeEnum parseFromCodeValue(String codeValue)
        {
            foreach (CaptchaTypeEnum e in values)
            {
                if (e.codeValue == codeValue) { return e; }
            }
            return null;
        }

        /// <summary>
        /// 根据codeValue获取描述
        /// </summary>
        /// <param name="codeValue"></param>
        /// <returns></returns>
        public static String getCodeDescByCodeBalue(String codeValue)
        {
            CaptchaTypeEnum enumItem = parseFromCodeValue(codeValue);
            return enumItem == null ? "" : enumItem.getCodeDesc();
        }

        /// <summary>
        /// 验证codeValue是否有效
        /// </summary>
        /// <param name="codeValue"></param>
        /// <returns></returns>
        public static bool validateCodeValue(String codeValue) { return parseFromCodeValue(codeValue) != null; }

        /// <summary>
        /// 列出所有值字符串
        /// </summary>
        /// <returns></returns>
        public static String getString()
        {
            StringBuilder buffer = new StringBuilder();
            foreach (CaptchaTypeEnum e in values)
            {
                if (buffer.Length > 0)
                {
                    buffer.Append(',');
                }
                buffer.Append(e.codeValue).Append("--").Append(e.getCodeDesc());
            }
            return buffer.ToString();
        }
    }
}
