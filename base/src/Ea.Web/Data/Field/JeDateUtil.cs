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

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// jeDate控件补助类
    /// </summary>
    public static class JeDateUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static string GetFormat(AbstractDateTimeBfield bfield )
        {
            ParseOptions(bfield, out string format, out _);
            return format;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="format"></param>
        /// <param name="onClose">选中日期后自动关闭</param>
        internal static void ParseOptions(AbstractNativeBfield bfield, out string format, out bool onClose)
        {
            onClose = true;

            // 绝对时间（高精度）无编辑精度概念，按完整精度显示
            if (!(bfield is AbstractDateTimeBfield dateTimeBfield))
            {
                format = "YYYY-MM-DD hh:mm:ss";
                return;
            }

            switch (dateTimeBfield.EditingPrecise)
            {
                case DateTimePrecise.Year:
                    format = "YYYY";
                    onClose = false;
                    break;

                case DateTimePrecise.Month:
                    format = "YYYY-MM";
                    onClose = false;
                    break;

                case DateTimePrecise.Day:
                    format = "YYYY-MM-DD";
                    onClose = false;
                    break;

                case DateTimePrecise.Hour:
                    format = "YYYY-MM-DD hh";
                    break;

                case DateTimePrecise.Minute:
                    format = "YYYY-MM-DD hh:mm";
                    break;

                case DateTimePrecise.Second:
                    format = "YYYY-MM-DD hh:mm:ss";
                    break;

                default:
                    format = "YYYY-MM-DD";
                    break;
            }
        }
    }
}
