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

using System.Text;
using System;
//using WkHtmlToPdfDotNet;
//using WkHtmlToPdfDotNet.Contracts;

namespace Ea.Web.Pdf
{
    /// <summary>
    /// 
    /// </summary>
    public static class PdfUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="url"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public static byte[] ToPdf(Kernel kernel, string url, string content)
        {
            /*
            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings() { Top = 10 }
                },
                Objects = {
                    new ObjectSettings()
                    {
                        Page = url,
                        HtmlContent = content,
                        WebSettings = { DefaultEncoding = "utf-8" },
                        Encoding = Encoding.UTF8
                    },
                }
            };

            return GetConverter(kernel).Convert(doc);
            */
            throw new NotImplementedException("插件很大，需要用的时候再加上");
        }

        /*
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static IConverter GetConverter(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<IConverter>(() => new SynchronizedConverter(new PdfTools()));
        }*/
    }
}
