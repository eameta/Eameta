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
    public sealed class CaptchaBaseMapEnum
    {
        public static readonly CaptchaBaseMapEnum ROTATE = new CaptchaBaseMapEnum("ROTATE", "旋转拼图底图");
        public static readonly CaptchaBaseMapEnum ROTATE_BLOCK = new CaptchaBaseMapEnum("ROTATE_BLOCK", "旋转拼图旋转块底图");
        public static readonly CaptchaBaseMapEnum ORIGINAL = new CaptchaBaseMapEnum("ORIGINAL", "滑动拼图底图");
        public static readonly CaptchaBaseMapEnum SLIDING_BLOCK = new CaptchaBaseMapEnum("SLIDING_BLOCK", "滑动拼图滑块底图");
        public static readonly CaptchaBaseMapEnum PIC_CLICK = new CaptchaBaseMapEnum("PIC_CLICK", "文字点选底图");

        private static readonly CaptchaBaseMapEnum[] allValues = { ROTATE, ROTATE_BLOCK, ORIGINAL, SLIDING_BLOCK, PIC_CLICK };

        public string CodeValue { get; private set; }
        public string CodeDesc { get; private set; }

        private CaptchaBaseMapEnum(string codeValue, string codeDesc)
        {
            CodeValue = codeValue;
            CodeDesc = codeDesc;
        }

        /// <summary>
        /// 根据 codeValue 获取枚举
        /// </summary>
        /// <param name="codeValue"></param>
        /// <returns></returns>
        public static CaptchaBaseMapEnum ParseFromCodeValue(string codeValue)
        {
            foreach (CaptchaBaseMapEnum e in allValues)
            {
                if (e.CodeValue == codeValue)
                {
                    return e;
                }
            }
            return null;
        }

        /// <summary>
        /// 根据 codeValue 获取描述
        /// </summary>
        /// <param name="codeValue"></param>
        /// <returns></returns>
        public static string GetCodeDescByCodeValue(string codeValue)
        {
            CaptchaBaseMapEnum enumItem = ParseFromCodeValue(codeValue);
            return enumItem == null ? "" : enumItem.CodeDesc;
        }

        /// <summary>
        /// 验证 codeValue 是否有效
        /// </summary>
        /// <param name="codeValue"></param>
        /// <returns></returns>
        public static bool ValidateCodeValue(string codeValue)
        {
            return ParseFromCodeValue(codeValue) != null;
        }

        /// <summary>
        /// 列出所有值字符串
        /// </summary>
        /// <returns></returns>
        public static string GetString()
        {
            System.Text.StringBuilder buffer = new System.Text.StringBuilder();
            for (int i = 0; i < allValues.Length; i++)
            {
                CaptchaBaseMapEnum e = allValues[i];
                buffer.Append(e.CodeValue).Append("--").Append(e.CodeDesc);
                if (i < allValues.Length - 1)
                {
                    buffer.Append(", ");
                }
            }
            return buffer.ToString().Trim();
        }
    }
}
