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
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Meta;

namespace Ea.Web.Pdf
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_URL, typeof(string), false)]
    [QueryString(PARAM_CONTENT, typeof(string), false)]
    [GuidAttribute("797f8c03-beba-4994-b0dc-75374741619f")] //038c7f79babe9449b0dc75374741619f
    public sealed class GetFile: AbstractHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_CONTENT = "content";
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_URL = "url";

        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            string content = QueryString.Get<string>(PARAM_CONTENT, null);
            string url = QueryString.Get<string>(PARAM_URL, null);
            //byte[] pdf = PdfUtil.ToPdf(Kernel, url, content);

            FileTransfer fileTransfer = new FileTransfer();
            fileTransfer.MimeType = "application/pdf";
            fileTransfer.FileName = "a.pdf";
            //fileTransfer.Transfer(HttpContext, pdf);
        }
    }
}
