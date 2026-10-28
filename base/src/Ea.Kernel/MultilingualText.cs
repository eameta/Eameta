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

using System.Globalization;
using Ea.Globalization;

namespace Ea
{
    /// <summary>
    /// 多语言文本基类，这里并不存放文本，只是提供统一的读接口。
    /// </summary>
    public abstract class MultilingualText
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Get(IRunningContext runningContext)
        {
            return InnerGet(runningContext, CultureInfo.CurrentUICulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="cultureInfo"></param>
        /// <returns></returns>
        public string Get(IRunningContext runningContext, CultureInfo cultureInfo)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(cultureInfo), cultureInfo);
            return InnerGet(runningContext, cultureInfo);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected abstract string InnerGet(IRunningContext runningContext, CultureInfo culture);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static MultilingualText CreateObject(object value)
        {
            return new ObjectMultilingualText(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static MultilingualText Create(Func<IRunningContext, string> handler)
        {
            ArgumentValidation.CheckNull(nameof(handler), handler);
            return new HandlerMultilingualText(handler);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="separator"></param>
        /// <param name="segments"></param>
        /// <returns></returns>
        public static MultilingualText Join(MultilingualText separator, params MultilingualText[] segments)
        {
            return new JoinMultilingualText(separator, segments);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="segments"></param>
        /// <returns></returns>
        public static MultilingualText JoinDot(params MultilingualText[] segments)
        {
            return new JoinMultilingualText(new PlainMultilingualText(@"."), segments);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="segments"></param>
        /// <returns></returns>
        public static MultilingualText JoinSlash(params MultilingualText[] segments)
        {
            return new JoinMultilingualText(new PlainMultilingualText(@"/"), segments);
        }
    }
}
