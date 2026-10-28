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

namespace Ea
{
    /// <summary>
    /// 小数舍入方式
    /// </summary>
    public enum DecimalRounding
    {
        /// <summary>
        /// 银行家舍入（中点取偶），平台默认方式
        /// </summary>
        HalfEven = 0,

        /// <summary>
        /// 四舍五入（中点远离零）
        /// </summary>
        HalfAwayFromZero = 1,

        /// <summary>
        /// 截断（向零舍入）
        /// </summary>
        Truncate = 2
    }

    /// <summary>
    /// 小数舍入方式工具
    /// </summary>
    public static class DecimalRoundingUtil
    {
        /// <summary>
        /// 转换为 .NET 的中点舍入方式
        /// </summary>
        /// <param name="rounding"></param>
        /// <returns></returns>
        public static MidpointRounding ToMidpointRounding(DecimalRounding rounding)
        {
            switch (rounding)
            {
                case DecimalRounding.HalfAwayFromZero:
                    return MidpointRounding.AwayFromZero;

                case DecimalRounding.Truncate:
                    return MidpointRounding.ToZero;

                default:
                    return MidpointRounding.ToEven;
            }
        }
    }
}
